using Dapper;
using Npgsql;
using Tp.TripManagement.Data;
using Tp.TripManagement.Models;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.TourManagement;

/// <summary>Ids of a seeded tour, so a test can point at exact rows.</summary>
public sealed record TourSeed(Guid TourId, IReadOnlyList<Guid> TripIds, IReadOnlyList<Guid> RoomIds);

/// <summary>How many rows each apptour table holds for one group: <paramref name="Tours"/>, <paramref name="Trips"/>, <paramref name="Rooms"/>, <paramref name="Assignments"/> </summary>
public sealed record TourRows(int Tours, int Trips, int Rooms, int Assignments)
{
    public static readonly TourRows None = new(0, 0, 0, 0);
}
public static class TourHelper
{
 public static void ModifyTourEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Entry(tour).Property(t=> t.Name).CurrentValue = "New tour name";
        dbContext.Entry(trip).Property(t=> t.Location).CurrentValue = "New trip location";
        dbContext.Entry(room).Property(t=> t.Name).CurrentValue = "New room name";
    }
    public static void AddTourEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Tours.Add(tour); dbContext.Trips.Add(trip); dbContext.Rooms.Add(room);
    }
    public static void DeleteTourEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Tours.Remove(tour); dbContext.Trips.Remove(trip); dbContext.Rooms.Remove(room);
    }
    public static (Tour,Trip,Room) InitTourEntities()
    {
        var tour = new Tour("Tour 1");
        var trip = new Trip("Location trip", new DateOnly(), new DateOnly(), tour.Id);
        var room = new Room("Room 1", trip.Id);
        return (tour, trip, room);
    }

    public static async Task<TourSeed> SeedTourAsync(this TestFactory app, Guid groupId, int ownerId,  IReadOnlyList<Guid> memberIds, int trips = 2, int roomsPerTrip = 2)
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

     public static async Task AssignMemberAsync(this TestFactory app, Guid groupId, Guid tripId, Guid roomId, Guid memberId)
    {
        await using var conn = new NpgsqlConnection(app.ConnectionString);
        await conn.ExecuteAsync("""

            insert into apptour."MemberRoom" ("RoomId", "GroupMemberId", "GroupId", "TripId")
            values (@roomId, @memberId, @groupId, @tripId)
            """, new { roomId, memberId, groupId, tripId });
    }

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

    /// <summary>Soft-delete stamp of a row.</summary>
    public sealed record DeletionStamp(Guid Id, string Name, DateTime? DeletedAt, Guid? DeletionId);

}