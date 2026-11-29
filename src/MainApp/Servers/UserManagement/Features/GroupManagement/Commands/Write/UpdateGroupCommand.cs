using System.Collections.Frozen;
using System.Numerics;
using FluentValidation;
using GroupManagement.Data;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.Dto;
using Tp.GroupManagement.GroupScoped;
using Tp.GroupManagement.Models.Group;

namespace Tp.GroupManagement.Cqrs.Commands;

public record UpdateGroupCommand(GroupWriteDto payload) : WriteGroupCommand(payload);
public sealed class UpdateGroupCommandValidator : AbstractValidator<UpdateGroupCommand>
{
    public UpdateGroupCommandValidator()
    {

    }
}

public sealed class UpdateGroupCommandHandler(GroupDbContext dbContext, IGSContext gsContext ) : IRequestHandler<UpdateGroupCommand, CreatedDto>
{
    public async Task<CreatedDto> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
    {
        if (!GroupPermission.CanEditGroup(gsContext.GroupActor)) throw new ForbiddenException("User cannot edit group");
        var payload = request.Payload;
        var groupId = gsContext.GroupId;


        await using var tx = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var group = await dbContext.Groups.FromSql<AppGroup>($"""SELECT * FROM appgroup."Groups" WHERE "Id" = {groupId} FOR UPDATE""").Include(g=> g.Members).SingleOrDefaultAsync(cancellationToken)
            ?? throw new ForbiddenException();
        group.Name = payload.Name;
        group.Description = payload.Description;

        var members = group.Members.ToDictionary(m=>m.Id);
        var changes = payload.Members;
        var mergedMembers = ChangeSetHelper.Merge(group.Members.Select(m=> new GroupMemberWriteDto(m.Id, m.Name, m.GroupRole, m.InvitedEmail) ), changes);

        //Check dup Ids in deleted, prevent bypass tier limit
        var dupIds = ChangeSetHelper.FindDuplicates(changes.Deleted );
        if (dupIds.Count > 0) throw new ValidationException($"Ids duplicated {String.Join(",", dupIds)}");
        //Check dup Ids in join set of updated and added, prevent 2 update on 1 entities
        dupIds = ChangeSetHelper.FindDuplicates(mergedMembers.Select(m=> m.Id));
        if (dupIds.Count > 0) throw new ValidationException($"Ids duplicated {String.Join(",", dupIds)}");
        //Check dup Ids in join set of updated and deleted, prevent updating a deleted entities
        dupIds = ChangeSetHelper.FindDuplicates(changes.Deleted.Concat(changes.Updated.Select(u=> u.Id)));
        if (dupIds.Count > 0) throw new ValidationException($"Ids duplicated {String.Join(",", dupIds)}");
        //Check invalid Names in members (under 40 chars, not-empty, not duplicated)
        var invalidNames = MemberNamePolicy.FindInvalidNames(mergedMembers.Select(m=> m.Name));
        if (invalidNames.Count > 0) throw new ValidationException($"Names invalids {String.Join(",", invalidNames)}");

        AppBoundaries.EnsureWithInLitmit(group.Tier, AppEntity.GroupMember, members.Count, changes.Added.Count, changes.Deleted.Count);


        foreach(var deleteId in changes.Deleted)
        {
            if (!members.TryGetValue(deleteId, out var current))
            {
                throw new ValidationException($"Id invalid {deleteId}");
            };

            var memberTarget = new MemberTarget(current.Id, current.GroupRole, current.CreatedBy, group.OwnerId == current.UserId);
            if (!GroupPermission.CanDeleteMember(gsContext.GroupActor, memberTarget)) throw new ForbiddenException("cannot delete member");
            dbContext.Members.Remove(current);
        }


        foreach(var update in changes.Updated)
        {
            if (!members.TryGetValue(update.Id, out var current))
            {
                throw new ValidationException($"Id invalid {update.Id}");
            };
            var memberTarget = new MemberTarget(current.Id, current.GroupRole, current.CreatedBy, group.OwnerId == current.UserId);
            if (current.Name != update.Name && !GroupPermission.CanChangeName(gsContext.GroupActor, memberTarget))
                throw new ForbiddenException("cannot change name");
            if (current.GroupRole != update.Role && !GroupPermission.CanChangeRole(gsContext.GroupActor, memberTarget))
                throw new ForbiddenException("cannot change role");
            current.Name =  update.Name;
            current.GroupRole = update.Role;

        }

        foreach(var added in changes.Added)
        {
            if (!GroupPermission.CanAddMember(gsContext.GroupActor, added.Role))
                throw new ForbiddenException("cannot add primary");
            var newMember = new AppGroupMember() {Id = Guid.NewGuid(), GroupId = groupId, Name = added.Name, InvitedEmail = added.Email, GroupRole = added.Role};
            dbContext.Members.Add(newMember);
        }



        await dbContext.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);


        return new CreatedDto(groupId);
    }
}