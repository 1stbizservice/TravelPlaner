using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tp.GroupManagement.GroupScoped;
using Tp.Contracts;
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
using static Tp.UserManagement.Tests.TourManagement.TourHelper;
using Xunit.Abstractions;
using Tp.UserManagement.Tests.TourManagement;
using Tp.TripManagement.Cqrs.Dtos;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tp.UserManagement.Tests.GroupManagement;

[Collection(ApiCollection.Name)]
[Trait("Category", "GroupScopedTest")]
public class GroupScopedTest(TestFactory app, ITestOutputHelper output) : DbTestBase(app)
{
    private readonly ITestOutputHelper _output = output;
    public static Guid SetNewGroupScope(DbScope db)
    {
        var groupId = Guid.NewGuid();
        db.AsMember(groupId, Guid.NewGuid());
        return groupId;
    }
    public static async Task<bool> AssertGroupScopedEntitiesExists(TripDbContext dbContext, Tour tour, Trip trip, Room room)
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


    private static async Task<( TripDbContext, Tour, Trip, Room)> ArrangeScopedEntities(DbScope db, bool isAsync = false, bool setScope = true)
    {
        var dbContext = db.TripDb;
        var (tour, trip, room)  = InitTourEntities();

        //Act-1, add Tour, Trip, Room without GroupId;
        AddTourEntities(dbContext, tour, trip, room);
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
        ModifyTourEntities(dbContext, tour, trip, room);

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

        ModifyTourEntities(dbContext, tour, trip, room);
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
        DeleteTourEntities(dbContext, tour, trip, room);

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
        DeleteTourEntities(dbContext, tour, trip, room);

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
    [InlineData("/$TourId", "Tour")]
    [InlineData("/Trip/$TripId", "Tour")]
    public async Task Fetch_group_scoped_resources_from_not_belonging_user_throws_404(string endpoint, string controller = "Group")
    {
        await using var db = App.NewDbScope();
        //Act-1, Create userA and login
        var userA =  await App.CreateUserAsync("UserA@mail.com");
        var userB = await App.CreateUserAsync("UserB@mail.com");

        var (client, _) = await App.AuthenticatedClientAsync(userA);
        //Act-2, Set new Group scope, add Group, GroupMember for UserA
        var group2 = await App.CreateAndInsertGroupAsync(userB);
          var group3 = await  App.CreateAndInsertGroupAsync(userA);
        var group1 = await App.CreateAndInsertGroupAsync(userA);


        var (tour, trip, room) = TourHelper.InitTourEntities();
        db.AsMember(group1.Id, group1.Members[0].Id);
        db.TripDb.Tours.Add(tour);
        db.TripDb.Trips.Add(trip);
        db.TripDb.Rooms.Add(room);
        await db.TripDb.SaveChangesAsync();


        //Act-3, Try get group resources of group 1 with user A, expect return 200
        var  url = $"/api/{controller}/{group1.Id}{endpoint}?PageNumber=1&PageSize=10";
        url = url.Replace("$TourId", tour.Id.ToString());
        url = url.Replace("$TripId", trip.Id.ToString());
        var res = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get,url ));
         var str = await res.Content.ReadAsStringAsync();

                        _output.WriteLine($"Bugs: {url}, {str}");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);

        var jsonOpts = new JsonSerializerOptions()
        {
             PropertyNameCaseInsensitive = true
        };
        jsonOpts.Converters.Add(new JsonStringEnumConverter());



        switch (controller)
        {
            case "Group":
                switch (endpoint)
                {
                    case "":
                        //GroupDto
                        var groupDto = await res.Content.ReadFromJsonAsync<GroupDto>();
                        Assert.Equal(group1.Id, groupDto?.Id);
                        break;
                    case "/Members":
                        var memberDtos = (await res.Content.ReadFromJsonAsync<PageResultDto<GroupMemberDto>>())?.Payload;
                        Assert.NotNull(memberDtos);
                        Assert.All(memberDtos, (member)=> Assert.Equal(group1.Id, member.GroupId));
                        break;
                    case "/Member":
                        var userMemberDto = await res.Content.ReadFromJsonAsync<UserGroupMemberDto>();
                        Assert.Equal(group1.Id, userMemberDto?.GroupId);
                        Assert.Equal(group1.Members[0].Id, userMemberDto?.Id);
                        break;
                    case "/Stat":


                        var groupStatDto = await res.Content.ReadFromJsonAsync<GroupStatDto>();

                        Assert.Equal(2, groupStatDto?.GroupsCount);
                        break;
                }
                break;
            case "Tour":
                switch (endpoint)
                {
                    case "":
                        var tourDtos = (await res.Content.ReadFromJsonAsync<PageResultDto<TourDto>>(jsonOpts))?.Payload;
                        Assert.NotNull(tourDtos);
                        Assert.Single(tourDtos);
                        break;
                    case "/Stat":
                        var tourStatDto = await res.Content.ReadFromJsonAsync<TourStatDto>();
                        Assert.Equal(1, tourStatDto?.Total);
                        break;
                    case "/$TourId":
                        var tripDtos = (await res.Content.ReadFromJsonAsync<PageResultDto<TripDto>>())?.Payload;
                        Assert.NotNull(tripDtos);
                        Assert.Single(tripDtos);
                        break;
                    case "/Trip/$TripId":
                        var roomDtos = (await res.Content.ReadFromJsonAsync<PageResultDto<RoomDto>>())?.Payload;
                        Assert.NotNull(roomDtos);
                        Assert.Single(roomDtos);
                        break;
                }
                break;
        }


        //Act-4, Create userB and login
        (client, _) = await App.AuthenticatedClientAsync(userB);
        //Act-5, Try get group resources of group 1 while logged as userB (not belong to group 1), expect return 404
        res = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, url));

        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);

        //Act-6: Expect GSMiddleware throw 404 before Controller get first group in empty group list
        await db.GroupDb.Groups.Where(g=> g.Id == group2.Id).ExecuteDeleteAsync();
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