using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tp.GroupManagement.Service;
using Tp.TripManagement.Data;
using Tp.TripManagement.Models;
using Tp.TripManagement.Services;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.Group;

[Collection(ApiCollection.Name)]
[Trait("Category", "GroupScopedTest")]
public class GroupScopedTest(TestFactory app) : DbTestBase(app)
{

    private Guid SetNewGroupScope(DbScope db)
    {
        var groupId = Guid.NewGuid();
        db.AsMember(groupId, Guid.NewGuid());
        return groupId;
    }

    private async Task<bool> AssertGroupScopedEntitiesExists(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        var hasRowTour = await dbContext.Tours.Where(t => t.Id == tour.Id).AnyAsync();
        var hasRowTrip = await dbContext.Trips.Where(t => t.Id == trip.Id).AnyAsync();
        var hasRowRoom = await dbContext.Rooms.Where(t => t.Id == room.Id).AnyAsync();
        return hasRowTour && hasRowTrip && hasRowRoom;
    }
    private async Task<bool> AssertGroupScopedEntitiesNotChanged(Guid tourId, Guid tripId , Guid roomId, string tourName, string tripLocation, string roomName)
    {
        await using var db =  App.NewDbScope();
        var dbContext = db.TripDb;
        var existedTour = await dbContext.Tours.AsNoTracking().IgnoreQueryFilters().Where(t=>t.Id == tourId && t.Name == tourName).AnyAsync();
        var existedTrip = await dbContext.Trips.AsNoTracking().IgnoreQueryFilters().Where(t=>t.Id == tripId && t.Location == tripLocation).AnyAsync();
        var existedRoom = await dbContext.Rooms.AsNoTracking().IgnoreQueryFilters().Where(t=>t.Id == roomId && t.Name == roomName).AnyAsync();
        return existedTour && existedTrip && existedRoom;

    }
    private (Tour,Trip,Room) InitEntities()
    {
        var tour = new Tour("Group 1");
        var trip = new Trip("Location trip", new DateOnly(), new DateOnly(), tour.Id);
        var room = new Room("Room 1", trip.Id);
        return (tour, trip, room);
    }
    private void ModifyEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Entry(tour).Property(t=> t.Name).CurrentValue = "New tour name";
        dbContext.Entry(trip).Property(t=> t.Location).CurrentValue = "New trip location";
        dbContext.Entry(room).Property(t=> t.Name).CurrentValue = "New room name";
    }
    private void AddEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Tours.Add(tour); dbContext.Trips.Add(trip); dbContext.Rooms.Add(room);
    }
     private void DeleteEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Tours.Remove(tour); dbContext.Trips.Remove(trip); dbContext.Rooms.Remove(room);
    }
    private async Task<( TripDbContext, Tour, Trip, Room)> ArrangeScopedEntities(DbScope db, bool isAsync = false, bool setScope = true)
    {
        var dbContext = db.TripDb;
        var (tour, trip, room)  = InitEntities();

        //Act-1, add Tour, Trip, Room without GroupId;
        AddEntities(dbContext, tour, trip, room);
        //Act-2, set group scope and save;
        if (setScope)
        {
            var groupId1 = SetNewGroupScope(db);
        }
        if (isAsync) await dbContext.SaveChangesAsync();
        else dbContext.SaveChanges();

        var checkResult = await AssertGroupScopedEntitiesExists(dbContext, tour, trip, room);
        if (!checkResult) throw new Exception("At least 1 entitiy not saved");
        return ( dbContext, tour, trip, room);
    }
    [Fact]
    public async Task Set_scoped_groupId_then_modify_groupId_throw_sync()
    {
        await using var db =  App.NewDbScope();
        var ( dbContext, tour,  trip, room) = await ArrangeScopedEntities(db);

        //Act-3, set groupScopedId to groupId2, modify Tour, Trip, Room (scoped to groupId1), expect to throw
        var groupId2 = SetNewGroupScope(db);
        var initTourName = tour.Name; var initTripLocation = trip.Location; var initRoomName = room.Name;
        ModifyEntities(dbContext, tour, trip, room);

        var ex = Assert.Throws<InvalidOperationException>( () =>
        {
            dbContext.SaveChanges();
        });
        Assert.Contains("invalid groupId", ex.Message);


        var checkResult = await AssertGroupScopedEntitiesNotChanged(tour.Id, trip.Id, room.Id, initTourName, initTripLocation, initRoomName);
        Assert.True(checkResult);

    }

     [Fact]
    public async Task Set_scoped_groupId_then_modify_groupId_throw_async()
     {
        //Arrange
        await using var db =  App.NewDbScope();
        var ( dbContext, tour,  trip, room) = await ArrangeScopedEntities(db,true);

        //Act-3, set groupScopedId to groupId2, modify Tour, Trip, Room (scoped to groupId1), expect to throw
        var groupId2 = SetNewGroupScope(db);
        var initTourName = tour.Name; var initTripLocation = trip.Location; var initRoomName = room.Name;

        ModifyEntities(dbContext, tour, trip, room);
        var ex =  await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await dbContext.SaveChangesAsync();
        });
        Assert.Contains("invalid groupId", ex.Message);


        var checkResult = await AssertGroupScopedEntitiesNotChanged(tour.Id, trip.Id, room.Id, initTourName, initTripLocation, initRoomName);
        Assert.True(checkResult);
    }
    [Fact]
    public async Task Set_scoped_groupId_then_delete_cross_scoped_throw_sync()
    {
        //Arrange
        await using var db =  App.NewDbScope();
        var ( dbContext, tour,  trip, room) = await ArrangeScopedEntities(db);

        //Act-3, set groupScopedId to groupId2, delete Tour, Trip, Room (scoped to groupId1), expect to throw
        var groupId2 = SetNewGroupScope(db);
        DeleteEntities(dbContext, tour, trip, room);

        var ex =  Assert.Throws<InvalidOperationException>( () =>
        {
            dbContext.SaveChanges();
        });
        Assert.Contains("invalid groupId", ex.Message);

        var checkResult = await AssertGroupScopedEntitiesNotChanged(tour.Id, trip.Id, room.Id, tour.Name, trip.Location, room.Name);
        Assert.True(checkResult);

    }

    [Fact]
    public async Task Set_scoped_groupId_then_delete_cross_scoped_throw_async()
    {
        //Arrange
        await using var db =  App.NewDbScope();
        var ( dbContext, tour,  trip, room) = await ArrangeScopedEntities(db,true);

        //Act-3, set groupScopedId to groupId2, delete Tour, Trip, Room (scoped to groupId1), expect to throw
        var groupId2 = SetNewGroupScope(db);
        DeleteEntities(dbContext, tour, trip, room);

         var ex =  await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await dbContext.SaveChangesAsync();
        });
        Assert.Contains("invalid groupId", ex.Message);

        var checkResult = await AssertGroupScopedEntitiesNotChanged(tour.Id, trip.Id, room.Id, tour.Name, trip.Location, room.Name);
        Assert.True(checkResult);

    }
    [Fact]
    public async Task Not_set_scoped_groupId_then_add_entities_throw_sync()
    {
        await using var db =  App.NewDbScope();
        var ex =  await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            var (dbContext, tour,  trip, room) = await ArrangeScopedEntities(db, false, false);
        });
        Assert.Contains("unset", ex.Message);
    }
    [Fact]
    public async Task Not_set_scoped_groupId_then_add_entities_throw_async()
    {
        await using var db =  App.NewDbScope();
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            var ( dbContext, tour,  trip, room) = await ArrangeScopedEntities(db, true, false);
        });
        Assert.Contains("unset", ex.Message);

    }

}