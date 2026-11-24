using System.Numerics;
using GroupManagement.Data;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.GroupManagement.Dto;
using Tp.GroupManagement.GroupScoped;
using Tp.GroupManagement.Models.Group;

namespace Tp.GroupManagement.Cqrs.Commands;

public record UpdateGroupCommand(GroupWriteDto payload) : WriteGroupCommand(payload);

public sealed class UpdateGroupCommandHandler(GroupDbContext dbContext, ICurrentUser user, IGSContext gsContext ) : IRequestHandler<UpdateGroupCommand, CreatedDto>
{
    public async Task<CreatedDto> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
    {
        if (!GroupPermission.CanEditGroup(gsContext.GroupActor)) throw new ForbiddenException("User cannot edit group");
        var payload = request.payload;
        var groupId = gsContext.GroupId;

        await using var tx = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            AppLockKey.GetXactLockQuery(AppLockKey.GroupOwner, BitConverter.ToInt32(groupId.ToByteArray() )), cancellationToken);


        var group = await dbContext.Groups.FromSql<AppGroup>($"""SELECT * FROM appgroup."Groups" WHERE "Id" = {groupId} FOR UPDATE""").Include(g=> g.Members).SingleOrDefaultAsync(cancellationToken)
            ?? throw new ForbiddenException();
        group.Name = payload.Name;
        group.Description = payload.Description;

        var members = group.Members.ToDictionary(m=>m.Id);
        var changes = payload.Members;
        if (changes.Updated.Select(u=> u.Id).Concat(changes.Deleted.Select(d=>d)).Any(id => !members.ContainsKey(id)))
            throw new ForbiddenException();

        foreach(var deleteId in changes.Deleted)
        {
            var current = members[deleteId];
            var memberTarget = new MemberTarget(current.Id, current.GroupRole, current.CreatedBy, group.OwnerId == current.UserId);
            if (!GroupPermission.CanDeleteMember(gsContext.GroupActor, memberTarget)) throw new ForbiddenException("cannot delete member");
            dbContext.Members.Remove(current);
        }


        foreach(var update in changes.Updated)
        {
            var current = members[update.Id];
            var memberTarget = new MemberTarget(current.Id, current.GroupRole, current.CreatedBy, group.OwnerId == current.UserId);
            if (current.Name != update.Name && !GroupPermission.CanChangeName(gsContext.GroupActor, memberTarget))
                throw new ForbiddenException("cannot change name");
            if (current.GroupRole != update.Role && !GroupPermission.CanChangeRole(gsContext.GroupActor, memberTarget))
                throw new ForbiddenException("cannot change role");
            members[current.Id].Name = update.Name;
            members[current.Id].GroupRole = update.Role;
        }

        AppBoundaries.EnsureWithInLitmit(user.Tier, AppEntity.GroupMember, members.Count, changes.Added.Count, changes.Deleted.Count);
        foreach(var added in changes.Added)
        {
            if (!GroupPermission.CanAddMember(gsContext.GroupActor, added.Role))
                throw new ForbiddenException("cannot add primary");
            dbContext.Members.Add(new AppGroupMember() {Id = added.Id, GroupId = groupId, Name = added.Name, InvitedEmail = added.Email, GroupRole = added.Role});

        }


        await dbContext.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);


        return new CreatedDto(groupId);
    }
}