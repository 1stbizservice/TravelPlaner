using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.TripManagement.Data;

namespace Tp.TripManagement.Cqrs.Queries;

public sealed class GroupDeletedHandler(TripDbContext dbContext): IIntegrationEventHandler<GroupDeleted>
{
    public async Task HandleAsync(GroupDeleted evt, CancellationToken ct)
    {
        var eventId =evt.EventId;
        var at = evt.OccurredAt;
        await using var tx = await dbContext.Database.BeginTransactionAsync(ct);
        var deleted = await dbContext.Tours.Where(t=> t.GroupId == evt.GroupId).ExecuteDeleteAsync(ct);
        deleted = await dbContext.Trips.Where(t=> t.GroupId == evt.GroupId).ExecuteDeleteAsync(ct);
        deleted = await dbContext.Rooms.Where(t=> t.GroupId == evt.GroupId).ExecuteDeleteAsync(ct);
        deleted = await dbContext.MemberRooms.Where(t=> t.GroupId == evt.GroupId).ExecuteDeleteAsync(ct);
        await tx.CommitAsync(ct);
    }
}