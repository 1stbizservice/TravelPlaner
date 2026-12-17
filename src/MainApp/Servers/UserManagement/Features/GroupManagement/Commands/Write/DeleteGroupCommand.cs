using GroupManagement.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.GroupScoped;
using Tp.GroupManagement.Models.Group;
using Tp.Policies;

namespace Tp.GroupManagement.Cqrs.Commands;

public sealed record DeleteGroupCommand(Guid GroupId) : IRequest;

public sealed class DeleteGroupCommandHandler(IGSContext gsContext, GroupDbContext dbContext, IIntegrationEventPublisher publisher) : IRequestHandler<DeleteGroupCommand>
{
    public async Task Handle(DeleteGroupCommand request, CancellationToken ct)
    {
        var groupId = gsContext.GroupId;
        if (!GroupPermission.CanDeleteGroup(gsContext.GroupActor)) throw new ForbiddenException("Cannot delete group");
        await using var tx = await dbContext.Database.BeginTransactionAsync(ct);
        await dbContext.Database.ExecuteSqlInterpolatedAsync($"""SELECT * FROM appgroup."Groups" WHERE "Id" = {groupId} FOR UPDATE""", ct);
        var group = await dbContext.Groups.Include(g => g.Members).Where(g => g.Id == groupId).SingleOrDefaultAsync(ct) ?? throw new ForbiddenException("Group deleted", field: "GroupId");
        var deletedAt = DateTime.UtcNow;
        var deletionId = Guid.CreateVersion7();
        group.DeletedAt = deletedAt;
        group.DeletionId = deletionId;
        group.Members.ForEach(m=>
        {
            m.DeletedAt = deletedAt;
            m.DeletionId = deletionId;
        });
        await dbContext.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        await publisher.PublishAsync(new GroupDeleted(deletionId, deletedAt, groupId), CancellationToken.None);





    }
}