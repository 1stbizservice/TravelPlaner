using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tp.GroupManagement.GroupScoped;
using Tp.Policies;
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
            var groupId1 = db.AsMember(Guid.NewGuid(), Guid.NewGuid(), 1, GroupActorRole.Owner);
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
        var groupId2 = db.AsMember(Guid.NewGuid(), Guid.NewGuid(), 1, GroupActorRole.Owner);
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
        var groupId2 = db.AsMember(Guid.NewGuid(), Guid.NewGuid(), 1, GroupActorRole.Owner);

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
        var groupId2 = db.AsMember(Guid.NewGuid(), Guid.NewGuid(), 1, GroupActorRole.Owner);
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
        var groupId2 = db.AsMember(Guid.NewGuid(), Guid.NewGuid(), 1, GroupActorRole.Owner);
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
    [InlineData("BrowseSingleGroup", "")]
    [InlineData("BrowseMembers", "/Members")]
    [InlineData("BrowseUserMember", "/Member")]
    [InlineData("BrowseTours", "", "Tour")]
    [InlineData("GetTourStat", "/Stat", "Tour")]
    [InlineData("BrowseTrips", "/$TourId", "Tour")]
    [InlineData("BrowseRooms" , "/Trip/$TripId", "Tour")]
    public async Task Fetch_group_scoped_resources_from_not_belonging_user_throws_404( string name, string endpoint, string controller = "Group")
    {
        await using var db = App.NewDbScope();

        const string urlPattern = "/api/$controller/$groupId$endpoint?PageNumber=1&PageSize=10";
        //Arrange: Add users, groups, tours, trips, rooms
        var userA =  await App.CreateUserAsync("UserA@mail.com");
        var userB = await App.CreateUserAsync("UserB@mail.com");

        var (clientA, _) = await App.AuthenticatedClientAsync(userA);
        var (clientB, _) = await App.AuthenticatedClientAsync(userB);


        var groupA2 = await App.CreateAndInsertGroupAsync(userA);
        var groupA1 = await App.CreateAndInsertGroupAsync(userA);
        var groupB1 = await  App.CreateAndInsertGroupAsync(userB);

        var memberA1 = groupA1.Members[0];
        var memberA2 = groupA2.Members[0];

        var (tourA1, tripA1, roomA1) = TourHelper.InitTourEntities();
        db.AsMember(groupA1.Id, memberA1.Id, userA.Id, GroupActorRole.Owner);
        db.TripDb.Tours.Add(tourA1);
        db.TripDb.Trips.Add(tripA1);
        db.TripDb.Rooms.Add(roomA1);
        await db.TripDb.SaveChangesAsync();

        var (tourA2, tripA2, roomA2) = TourHelper.InitTourEntities();
        db.AsMember(groupA2.Id, memberA2.Id,  userA.Id, GroupActorRole.Owner);
        db.TripDb.Tours.Add(tourA2);
        db.TripDb.Trips.Add(tripA2);
        db.TripDb.Rooms.Add(roomA2);
        await db.TripDb.SaveChangesAsync();



        var  urlA1 =urlPattern.Replace("$controller", controller).Replace("$groupId", groupA1.Id.ToString()).Replace("$endpoint", endpoint);
        urlA1 = urlA1.Replace("$TourId", tourA1.Id.ToString());
        urlA1 = urlA1.Replace("$TripId", tripA1.Id.ToString());
        var resA1 = await clientA.SendAsync(new HttpRequestMessage(HttpMethod.Get,urlA1 ));

        var  urlA2 =urlPattern.Replace("$controller", controller).Replace("$groupId", groupA2.Id.ToString()).Replace("$endpoint", endpoint);
        urlA2 = urlA2.Replace("$TourId", tourA2.Id.ToString());
        urlA2 = urlA2.Replace("$TripId", tripA2.Id.ToString());
        var resA2 = await clientA.SendAsync(new HttpRequestMessage(HttpMethod.Get,urlA2 ));

        Assert.Equal(HttpStatusCode.OK, resA1.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resA2.StatusCode);


         //Act-6, Cross group same owner API expect return empty page
        var  urlA12 = urlPattern.Replace("$controller", controller).Replace("$groupId", groupA1.Id.ToString()).Replace("$endpoint", endpoint);
        urlA12 = urlA12.Replace("$TourId", tourA2.Id.ToString());
        urlA12 = urlA12.Replace("$TripId", tripA2.Id.ToString());

        var resA12 = new HttpResponseMessage();
        if (name == "BrowseTrips" || name == "BrowseRooms")
        {
            resA12 =  await clientA.SendAsync(new HttpRequestMessage(HttpMethod.Get,urlA12 ));
            Assert.Equal(HttpStatusCode.OK, resA12.StatusCode);

        }

        switch (name)
        {
            case "BrowseSingleGroup":
                var groupDto = await resA1.Content.ReadFromJsonAsync<GroupReadDto>();
                Assert.Equal(groupA1.Id, groupDto?.Id);
                groupDto =  await resA2.Content.ReadFromJsonAsync<GroupReadDto>();
                Assert.Equal(groupA2.Id, groupDto?.Id);
                break;
            case "BrowseMembers":
                var memberDtos = (await resA1.Content.ReadFromJsonAsync<PageResultDto<GroupMemberReadDto>>())?.Payload;
                Assert.NotNull(memberDtos);
                Assert.Single(memberDtos);
                Assert.Equal(memberA1.Id, memberDtos[0].Id);

                memberDtos = (await resA2.Content.ReadFromJsonAsync<PageResultDto<GroupMemberReadDto>>())?.Payload;
                Assert.NotNull(memberDtos);
                Assert.Single(memberDtos);
                Assert.Equal(memberA2.Id, memberDtos[0].Id);
                break;
            case "BrowseUserMember":
                var userMemberDto = await resA1.Content.ReadFromJsonAsync<UserGroupMemberDto>();
                Assert.Equal(groupA1.Id, userMemberDto?.GroupId);
                Assert.Equal(memberA1.Id, userMemberDto?.Id);

                userMemberDto = await resA2.Content.ReadFromJsonAsync<UserGroupMemberDto>();
                Assert.Equal(groupA2.Id, userMemberDto?.GroupId);
                Assert.Equal(memberA2.Id, userMemberDto?.Id);
                break;
            case "BrowseTours":
                var tourDtos = (await resA1.Content.ReadFromJsonAsync<PageResultDto<TourReadDto>>(ApiHelper.JsonEnumOptions()))?.Payload;
                Assert.NotNull(tourDtos);
                Assert.Single(tourDtos);
                var tour = tourDtos[0];
                Assert.Equal(tourA1.Id, tour.Id);

                tourDtos = (await resA2.Content.ReadFromJsonAsync<PageResultDto<TourReadDto>>(ApiHelper.JsonEnumOptions()))?.Payload;
                Assert.NotNull(tourDtos);
                Assert.Single(tourDtos);
                tour = tourDtos[0];
                Assert.Equal(tourA2.Id, tour.Id);
                break;
            case "GetTourStat":
                var tourStatDto = await resA1.Content.ReadFromJsonAsync<TourStatDto>();
                var ms =  TimeSpan.FromMilliseconds(1);
                Assert.NotNull(tourStatDto);
                Assert.Equal(1, tourStatDto.Total);
                Assert.Equal(tourA1.CreatedAt, tourStatDto.LastAdded!.Value, ms);

                tourStatDto = await resA2.Content.ReadFromJsonAsync<TourStatDto>();
                Assert.NotNull(tourStatDto);
                Assert.Equal(1, tourStatDto.Total);
                Assert.Equal(tourA2.CreatedAt, tourStatDto.LastAdded!.Value, ms);
                break;
            case "BrowseTrips":
                var tripDtos = (await resA1.Content.ReadFromJsonAsync<PageResultDto<TripReadDto>>())?.Payload;
                Assert.NotNull(tripDtos);
                Assert.Single(tripDtos);
                var trip = tripDtos[0];
                Assert.Equal(tripA1.Id, trip.Id);

                tripDtos = (await resA2.Content.ReadFromJsonAsync<PageResultDto<TripReadDto>>())?.Payload;
                Assert.NotNull(tripDtos);
                Assert.Single(tripDtos);
                trip = tripDtos[0];
                Assert.Equal(tripA2.Id, trip.Id);

                tripDtos = (await resA12.Content.ReadFromJsonAsync<PageResultDto<TripReadDto>>())?.Payload;
                Assert.NotNull(tripDtos);
                Assert.Empty(tripDtos);
                break;
            case "BrowseRooms":
                var roomDtos = (await resA1.Content.ReadFromJsonAsync<PageResultDto<RoomReadDto>>())?.Payload;
                Assert.NotNull(roomDtos);
                Assert.Single(roomDtos);
                var room = roomDtos[0];
                Assert.Equal(roomA1.Id, room.Id);

                roomDtos = (await resA2.Content.ReadFromJsonAsync<PageResultDto<RoomReadDto>>())?.Payload;
                Assert.NotNull(roomDtos);
                Assert.Single(roomDtos);
                room = roomDtos[0];
                Assert.Equal(roomA2.Id, room.Id);

                roomDtos = (await resA12.Content.ReadFromJsonAsync<PageResultDto<RoomReadDto>>())?.Payload;
                Assert.NotNull(roomDtos);
                Assert.Empty(roomDtos);
                break;

        }




        //Act-5, Try get group resources of group 1 while logged as userB (not belong to group 1), expect return 404
        var resB = await clientB.SendAsync(new HttpRequestMessage(HttpMethod.Get, urlA1));
        Assert.Equal(HttpStatusCode.Forbidden, resB.StatusCode);
        resB = await clientB.SendAsync(new HttpRequestMessage(HttpMethod.Get, urlA2));
        Assert.Equal(HttpStatusCode.Forbidden, resB.StatusCode);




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
        var page = await res.Content.ReadFromJsonAsync<PageResultDto<GroupReadDto>>();

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal(0, page?.Total);

    }




}