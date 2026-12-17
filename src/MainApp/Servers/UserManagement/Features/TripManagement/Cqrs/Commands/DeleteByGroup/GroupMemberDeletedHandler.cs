using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.TripManagement.Data;

namespace Tp.TripManagement.Cqrs.Commands;

public sealed class GroupMemberDeletedHandler(TripDbContext dbContext): IIntegrationEventHandler<GroupMembersRemoved>
{
    public async Task HandleAsync(GroupMembersRemoved evt, CancellationToken ct)
    {
        var eventId =evt.EventId;
        var at = evt.OccurredAt;
        await using var tx = await dbContext.Database.BeginTransactionAsync(ct);
        var deleted = await dbContext.MemberRooms.IgnoreQueryFilters().Where(t=> t.GroupId == evt.GroupId &&  evt.MemberIds.Contains(t.GroupMemberId)).ExecuteDeleteAsync(ct);
        await tx.CommitAsync(ct);
    }
}