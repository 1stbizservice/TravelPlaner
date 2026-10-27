using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tp.GroupManagement.Service;
using Tp.TripManagement.Data;
using Tp.TripManagement.Models;
using Tp.TripManagement.Services;
using Tp.UserManagement.Models.App;
using Tp.UserManagement.Tests.Infrastructure;
using Tp.GroupManagement.Models;
using Tp.GroupManagement.Models.Group;
using Microsoft.AspNetCore.Http;
using Tp.UserManagement.Services;
using System.Net;
using System.Net.Http.Json;
using Tp.Cqrs.Common.Queries;
using Tp.GroupManagement.Dto;

namespace Tp.UserManagement.Tests.Group;

[Collection(ApiCollection.Name)]
[Trait("Category", "GroupScopedTest")]
public class GroupScopedTest(TestFactory app) : DbTestBase(app)
{

    private static Guid SetNewGroupScope(DbScope db)
    {
        var groupId = Guid.NewGuid();
        db.AsMember(groupId, Guid.NewGuid());
        return groupId;
    }
    private static async Task<bool> AssertGroupScopedEntitiesExists(TripDbContext dbContext, Tour tour, Trip trip, Room room)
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
    private static (Tour,Trip,Room) InitEntities()
    {
        var tour = new Tour("Group 1");
        var trip = new Trip("Location trip", new DateOnly(), new DateOnly(), tour.Id);
        var room = new Room("Room 1", trip.Id);
        return (tour, trip, room);
    }
    private static void ModifyEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Entry(tour).Property(t=> t.Name).CurrentValue = "New tour name";
        dbContext.Entry(trip).Property(t=> t.Location).CurrentValue = "New trip location";
        dbContext.Entry(room).Property(t=> t.Name).CurrentValue = "New room name";
    }
    private static void AddEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Tours.Add(tour); dbContext.Trips.Add(trip); dbContext.Rooms.Add(room);
    }
    private static void DeleteEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Tours.Remove(tour); dbContext.Trips.Remove(trip); dbContext.Rooms.Remove(room);
    }
    private static async Task<( TripDbContext, Tour, Trip, Room)> ArrangeScopedEntities(DbScope db, bool isAsync = false, bool setScope = true)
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

#region Throw IOE "Invalid GroupId" after MODIFY entities that not belong to set scoped group ID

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
#endregion

#region Throw IOE "Invalid GroupId" when DELETE entities that not belong to set scoped group ID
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
#endregion

#region Throw IOE "Unset GroupId" when ADD entities that NOT SET SCOPED groupID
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
#endregion

    [Theory]
    [InlineData("")]
    [InlineData("/Members")]
    [InlineData("/Member")]
    [InlineData("", "Tour")]
    [InlineData("/Stat", "Tour")]
    public async Task Fetch_group_scoped_resources_from_not_belonging_user_throws_404(string endpoint, string controller = "Group")
    {
        await using var db = App.NewDbScope();
        //Act-1, Create userA and login
        var userA =  await App.CreateUserAsync("UserA@mail.com");
        var (client, _) = await App.AuthenticatedClientAsync(userA);
        //Act-2, Set new Group scope, add Group, GroupMember for UserA
        var groupId = SetNewGroupScope(db);
        var group1 = new AppGroup() {Id = groupId, Name = "Group 1 of UserA"};
        var member1 = new AppGroupMember() {Id= Guid.NewGuid(),
         GroupId = groupId, GroupRole = Contracts.Group.AppMemberRole.PRIMARY,
         UserId = userA.Id};

        db.GroupDb.Groups.Add(group1);
        db.GroupDb.Members.Add(member1);

        await db.GroupDb.SaveChangesAsync();
        //Act-3, Try get group resources of group 1 with user A, expect return 200
        var  url = $"/api/{controller}/{groupId}{endpoint}?PageNumber=1&PageSize=10";
        var res = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get,url ));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);


        //Act-4, Create userB and login
        var userB = await App.CreateUserAsync("UserB@mail.com");
        (client, _) = await App.AuthenticatedClientAsync(userB);
        //Act-5, Try get group resources of group 1 while logged as userB (not belong to group 1), expect return 404
        res = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, url));

        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);


    }

    [Fact]
    public async Task Fetch_groups_for_user_not_have_a_group_return_empty_page()
    {
        await using var db = App.NewDbScope();
        var userA = new AppUser() {Email = "userA@mail.com"};
        await App.CreateUserAsync(userA.Email);
        var (client, _) = await App.AuthenticatedClientAsync(userA);

        var req = new HttpRequestMessage(HttpMethod.Get, $"/api/Group?PageNumber=1&PageSize=10");
        var res = await client.SendAsync(req);
        var page = await res.Content.ReadFromJsonAsync<PageResultDto<GroupDto>>();

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal(0, page?.Total);

    }




}