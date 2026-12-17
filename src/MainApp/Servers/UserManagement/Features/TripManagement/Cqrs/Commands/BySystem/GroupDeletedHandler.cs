using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.TripManagement.Data;

namespace Tp.TripManagement.Cqrs.Commands;

public sealed class GroupDeletedHandler(TripDbContext dbContext): IIntegrationEventHandler<GroupDeleted>
{
    public async Task HandleAsync(GroupDeleted evt, CancellationToken ct)
    {
        var eventId =evt.EventId;
        var at = evt.OccurredAt;
        await using var tx = await dbContext.Database.BeginTransactionAsync(ct);
        var deleted = await dbContext.Tours.IgnoreQueryFilters().Where(t=> t.GroupId == evt.GroupId).ExecuteDeleteAsync(ct);
        deleted = await dbContext.Trips.IgnoreQueryFilters().Where(t=> t.GroupId == evt.GroupId).ExecuteDeleteAsync(ct);
        deleted = await dbContext.Rooms.IgnoreQueryFilters().Where(t=> t.GroupId == evt.GroupId).ExecuteDeleteAsync(ct);
        deleted = await dbContext.MemberRooms.IgnoreQueryFilters().Where(t=> t.GroupId == evt.GroupId).ExecuteDeleteAsync(ct);
        await tx.CommitAsync(ct);
    }
}