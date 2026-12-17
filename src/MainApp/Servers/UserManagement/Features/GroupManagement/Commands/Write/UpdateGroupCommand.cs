using System.Collections.Frozen;
using System.Numerics;
using FluentValidation;
using FluentValidation.Results;
using GroupManagement.Data;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.Dto;
using Tp.GroupManagement.GroupScoped;
using Tp.GroupManagement.Models.Group;
using Tp.Policies;

namespace Tp.GroupManagement.Cqrs.Commands;

public record UpdateGroupCommand(GroupWriteDto payload) : WriteGroupCommand(payload);
public sealed class UpdateGroupCommandValidator : WriteGroupCommandValidator<UpdateGroupCommand>{}
public sealed class UpdateGroupCommandHandler(GroupDbContext dbContext, IGSContext gsContext, IIntegrationEventPublisher publisher) : IRequestHandler<UpdateGroupCommand, GroupCreatedDto>
{
    public async Task<GroupCreatedDto> Handle(UpdateGroupCommand request, CancellationToken ct)
    {
        if (!GroupPermission.CanEditGroup(gsContext.GroupActor)) throw new ForbiddenException("User cannot edit group");
        var payload = request.Payload;
        var groupId = gsContext.GroupId;

        await using var tx = await dbContext.Database.BeginTransactionAsync(ct);

        await dbContext.Database.ExecuteSqlInterpolatedAsync($"""SELECT * FROM appgroup."Groups" WHERE "Id" = {groupId} FOR UPDATE""", ct);

        var group = await dbContext.Groups.Include(g=> g.Members).SingleOrDefaultAsync(g=> g.Id == groupId, ct)
            ?? throw new ForbiddenException("Group deleted", field: "GroupId");
        //await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
        group.Name = payload.Name ?? group.Name;
        group.Description = payload.Description ?? group.Description;

        var members = group.Members.ToDictionary(m=>m.Id);
        var changes = payload.Members;


        //Check dup Ids in join set of updated and deleted, prevent updating a deleted entities
        var touched = changes.Deleted.Concat(changes.Updated.Select(u=> u.Id));
        var invalidIds = ChangeSetHelper.FindDuplicates(touched);
        if (invalidIds.Count > 0)
            throw new ValidationException([new ValidationFailure("Members", $"Ids duplicated {String.Join(",", invalidIds)}")]);
        //Check invalid Ids in updated and deleted, the Ids that not belong to members of current group
        invalidIds = [.. touched.Where(id=>!members.ContainsKey(id))];
        if (invalidIds.Count > 0)
             throw new ForbiddenException($"Id invalid {String.Join(",", invalidIds)}");

        var mergedMembers = ChangeSetHelper.Merge(group.Members.Select(m=> new GroupMemberWriteDto(m.Id, m.Name, m.GroupRole, m.InvitedEmail) ), changes);
        //Check invalid Names in members (under 40 chars, not-empty, not duplicated)
        var invalidNames = UserNamePolicy.FindInvalidNames(mergedMembers.Select(m=> m.Name!));
        if (invalidNames.Count > 0) throw new ValidationException([new ValidationFailure("Members", $"Names invalids {String.Join(",", invalidNames)}") ]);


        var deletionId = Guid.NewGuid();
        var deletedAt = DateTime.UtcNow;
        foreach(var deleteId in changes.Deleted)
        {
            var current = members[deleteId];
            var memberTarget = new MemberTarget(current.Id, current.GroupRole, current.CreatedBy, group.OwnerId == current.UserId);
            if (!GroupPermission.CanDeleteMember(gsContext.GroupActor, memberTarget)) throw new ForbiddenException("cannot delete member");
            current.DeletedAt = deletedAt;
            current.DeletionId = deletionId;
            // dbContext.Members.Update(current);
        }


        foreach(var update in changes.Updated)
        {
            var current = members[update.Id];
            var updatedName = update.Name.Trim();
            var memberTarget = new MemberTarget(current.Id, current.GroupRole, current.CreatedBy, group.OwnerId == current.UserId);
            if ( current.Name != updatedName  && !GroupPermission.CanChangeName(gsContext.GroupActor, memberTarget))
                throw new ForbiddenException("cannot change name");
            if ( update.Email is not null && !GroupPermission.CanChangeName(gsContext.GroupActor, memberTarget))
                 throw new ForbiddenException("cannot change member email");
            if (current.GroupRole != update.Role && !GroupPermission.CanChangeRole(gsContext.GroupActor, memberTarget))
                throw new ForbiddenException("cannot change role");
            if (current.UserId is not null &&update.Email is not null && update.Email != current.InvitedEmail)
                throw new ForbiddenException("user already accepted");
            current.Name =  updatedName;
            current.GroupRole = update.Role;
            current.InvitedEmail = update.Email ?? current.InvitedEmail;
        }

        foreach(var added in changes.Added)
        {
            if (!GroupPermission.CanAddMember(gsContext.GroupActor, added.Role))
                throw new ForbiddenException("cannot add primary");
            var newMember = new AppGroupMember() {Id = Guid.NewGuid(), GroupId = groupId, Name = added.Name.Trim(), InvitedEmail = added.Email ?? "", GroupRole = added.Role};
            dbContext.Members.Add(newMember);
        }

        TierLimit.EnsureWithInLimit(group.Tier, AppEntity.GroupMember, members.Count, changes.Added.Count, changes.Deleted.Count);

        await dbContext.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        //await Task.Delay(TimeSpan.FromSeconds(2));

        if (changes.Deleted.Count > 0 )
        {
            var deleteEvent = new GroupMembersRemoved(deletionId,deletedAt, groupId, changes.Deleted);
            await publisher.PublishAsync(deleteEvent, CancellationToken.None);
        }

        return new GroupCreatedDto(groupId);
    }
}