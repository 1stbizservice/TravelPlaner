// [Claude.Agent] TP-60 helpers for the group-delete flow tests.
using System.Net;
using Dapper;
using Npgsql;

namespace Tp.UserManagement.Tests.Infrastructure;

/// <summary>Ids of a seeded tour, so a test can point at exact rows.</summary>
public sealed record TourSeed(Guid TourId, IReadOnlyList<Guid> TripIds, IReadOnlyList<Guid> RoomIds);

/// <summary>How many rows each apptour table holds for one group.</summary>
public sealed record TourRows(int Tours, int Trips, int Rooms, int Assignments)
{
    public static readonly TourRows None = new(0, 0, 0, 0);
}

/// <summary>Soft-delete stamp of a group or member row.</summary>
public sealed record DeletionStamp(Guid Id, string Name, DateTime? DeletedAt, Guid? DeletionId);

/// <summary>
/// Seeding and raw-SQL reads for the delete tests. Reads use plain SQL on purpose:
/// EF's soft-delete and group-scope filters would hide exactly the rows these tests check.
/// </summary>
public static class DeletionHelper
{
    /// <summary>
    /// One tour with <paramref name="trips"/> trips and <paramref name="roomsPerTrip"/> rooms per trip.
    /// Every member gets a room in every trip (round-robin), so a 4-member group with defaults
    /// gives TourRows(1, 2, 4, 8).
    /// </summary>
    public static async Task<TourSeed> SeedTourAsync(this TestFactory app, Guid groupId, int ownerId,
        IReadOnlyList<Guid> memberIds, int trips = 2, int roomsPerTrip = 2)
    {
        var tourId = await app.InsertTourAsync(groupId, ownerId);
        var tripIds = new List<Guid>();
        var roomIds = new List<Guid>();
        var day = DateTime.UtcNow.Date;

        for (var t = 0; t < trips; t++)
        {
            var tripId = await app.InsertTripAsync(groupId, tourId, day.AddDays(t * 3), day.AddDays(t * 3 + 2), $"Trip {t}");
            tripIds.Add(tripId);

            var rooms = new List<Guid>();
            for (var r = 0; r < roomsPerTrip; r++) rooms.Add(await app.InsertRoomAsync(groupId, tripId, $"Room {r}"));
            roomIds.AddRange(rooms);

            for (var m = 0; m < memberIds.Count; m++)
                await app.AssignMemberAsync(groupId, tripId, rooms[m % rooms.Count], memberIds[m]);
        }
        return new TourSeed(tourId, tripIds, roomIds);
    }

    /// <summary>Puts one member into one room of one trip.</summary>
    public static async Task AssignMemberAsync(this TestFactory app, Guid groupId, Guid tripId, Guid roomId, Guid memberId)
    {
        await using var conn = new NpgsqlConnection(app.ConnectionString);
        await conn.ExecuteAsync("""
            insert into apptour."MemberRoom" ("RoomId", "GroupMemberId", "GroupId", "TripId")
            values (@roomId, @memberId, @groupId, @tripId)
            """, new { roomId, memberId, groupId, tripId });
    }

    /// <summary>Row counts of every apptour table for one group.</summary>
    public static async Task<TourRows> TourRowsAsync(this TestFactory app, Guid groupId)
    {
        await using var conn = new NpgsqlConnection(app.ConnectionString);
        return await conn.QuerySingleAsync<TourRows>("""
            select (select count(*)::int from apptour."Tours"      where "GroupId" = @groupId) as "Tours",
                   (select count(*)::int from apptour."Trips"      where "GroupId" = @groupId) as "Trips",
                   (select count(*)::int from apptour."Rooms"      where "GroupId" = @groupId) as "Rooms",
                   (select count(*)::int from apptour."MemberRoom" where "GroupId" = @groupId) as "Assignments"
            """, new { groupId });
    }

    /// <summary>The group row's soft-delete stamp, deleted or not.</summary>
    public static async Task<DeletionStamp> GroupStampAsync(this TestFactory app, Guid groupId)
    {
        await using var conn = new NpgsqlConnection(app.ConnectionString);
        return await conn.QuerySingleAsync<DeletionStamp>("""
            select "Id", "Name", "DeletedAt", "DeletionId" from appgroup."Groups" where "Id" = @groupId
            """, new { groupId });
    }

    /// <summary>Every member row of the group (deleted ones included), ordered by name.</summary>
    public static async Task<List<DeletionStamp>> MemberStampsAsync(this TestFactory app, Guid groupId)
    {
        await using var conn = new NpgsqlConnection(app.ConnectionString);
        var rows = await conn.QueryAsync<DeletionStamp>("""
            select "Id", "Name", "DeletedAt", "DeletionId" from appgroup."Members"
            where "GroupId" = @groupId order by "Name"
            """, new { groupId });
        return [.. rows];
    }

    /// <summary>
    /// Releases all requests at the same moment and returns their status codes in request order.
    /// Run race tests in a loop: one lucky ordering proves nothing.
    /// </summary>
    public static async Task<HttpStatusCode[]> FireTogetherAsync(params Func<Task<HttpResponseMessage>>[] requests)
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var running = requests.Select(async send =>
        {
            await gate.Task;
            using var res = await send();
            return res.StatusCode;
        }).ToArray();
        gate.SetResult();
        return await Task.WhenAll(running);
    }
}
