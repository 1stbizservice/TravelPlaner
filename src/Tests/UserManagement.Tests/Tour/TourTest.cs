using System.Net;
using System.Net.Http.Json;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Npgsql;
using Tp.AuthenScheme.Services;
using Tp.Contracts;
using Tp.Cqrs.Common.Queries;
using Tp.GroupManagement.Models.Group;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.TripManagement.Models;
using Tp.UserManagement.Models.App;
using Tp.UserManagement.Tests.GroupManagement;
using Tp.UserManagement.Tests.Infrastructure;
using Xunit.Abstractions;
using static Tp.UserManagement.Tests.TourManagement.TourHelper;

namespace Tp.UserManagement.Tests.TourManagement;


[Collection(ApiCollection.Name)]
[Trait("Category", "TourTest")]
public class TourTest(TestFactory app, ITestOutputHelper output): DbTestBase(app)
{
    private readonly ITestOutputHelper _output = output;

    [Fact]
    public async Task Insert_update_room_capacity_outside_range_0_10_throw_constraint_exception()
    {
        await using var db = App.NewDbScope();
        var user = await App.CreateUserAsync();
        var group = await App.CreateAndInsertGroupAsync(user);
        var (tour, trip, _) = TourHelper.InitTourEntities();
        var room = new Room("Room 1", trip.Id, -1);
        db.AsMember(group.Id, group.Members[0].Id, user.Id, GroupActorRole.Owner);
        var exp = await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
           TourHelper.AddTourEntities(db.TripDb, tour, trip, room);
           await db.TripDb.SaveChangesAsync();
        });
        var pg = Assert.IsType<PostgresException>(exp.InnerException);
        Assert.Equal(PostgresErrorCodes.CheckViolation, pg.SqlState);
        Assert.Equal("CK_Rooms_Capacity", pg.ConstraintName);

        db.TripDb.Rooms.Remove(room);
        room = new Room("Room 1", trip.Id, 2);
        db.TripDb.Rooms.Add(room);
        await db.TripDb.SaveChangesAsync();

        pg = await Assert.ThrowsAsync<PostgresException>(async () =>
        {
           await db.TripDb.Rooms.Where(r=> r.Id == room.Id) .ExecuteUpdateAsync((r)=> r.SetProperty(p=> p.Capacity, 11));
        });
        Assert.Equal(PostgresErrorCodes.CheckViolation, pg.SqlState);
        Assert.Equal("CK_Rooms_Capacity_Upper", pg.ConstraintName);



    }

    [Fact]
    public async Task Assign_member_to_room_in_diffirent_trips_not_throw()
    {
        await using var db = App.NewDbScope();
        //Arrange, Create 2 trips, each has 1 room, same group;
        var groupId = Guid.NewGuid();

        var user = await App.CreateUserAsync("user1@mail.com");
        var group = new AppGroup() {Id = groupId, Name = "Test group", OwnerId = user.Id};
        var owner = new AppGroupMember() {GroupId = groupId, UserId = user.Id, Name = user.UserName?? "Group owner", GroupRole = AppMemberRole.PRIMARY};
        var participant = new AppGroupMember() {GroupId = groupId, Name = user.UserName?? "Participant 1", GroupRole = AppMemberRole.PARTICIPANT};
        db.AsMember(groupId, owner.Id, user.Id, GroupActorRole.Owner);
        db.GroupDb.Groups.Add(group);
        db.GroupDb.Members.AddRange(owner, participant);
        await db.GroupDb.SaveChangesAsync();

        var (tour, tripA, roomA1) = InitTourEntities();
        var tripB = new Trip("Location trip 2", new DateOnly(), new DateOnly(), tour.Id);
        var roomB1 = new Room("Room 2", tripB.Id);


        db.TripDb.Tours.Add(tour);
        db.TripDb.Trips.AddRange(tripA, tripB);
        db.TripDb.Rooms.AddRange(roomA1, roomB1);
        await db.TripDb.SaveChangesAsync();


        //Act-1, Assign participant to room 1 trip A
        var rows = await  App.AssignMemberToRoomAsync(groupId, roomA1, participant.Id);
        Assert.Equal(1, rows);
        //Act-2, Assign  participant to room 1 trip B
        rows = await App.AssignMemberToRoomAsync(groupId, roomB1, participant.Id);
        Assert.Equal(1, rows);

        // await using var dbCheck = App.NewDbScope();
        // dbCheck.AsMember(groupId, owner.Id);
        // var roomMembers = await dbCheck.TripDb.MemberRooms.Where(r=> r.GroupMemberId == participant.Id).ToListAsync();
        // Assert.Equal(2, roomMembers.Count);
    }

    [Fact]
    public async Task Assign_member_to_rooms_same_trips_throw_duplicate_key_violation()
    {
         await using var db = App.NewDbScope();

        var participant = new AppGroupMember() { Name ="Participant 1", GroupRole = AppMemberRole.PARTICIPANT};

        var (user, group, userMember, tour, tripA, roomA1, client, _) = await InitUserGroupWithScopedTourEntities(db, participant);
        var roomB1 = new Room("Room 2", tripA.Id);
        var roomA2 = new Room("Room 3", tripA.Id);
        db.TripDb.Rooms.AddRange( roomA2, roomB1);


        //Act-1, Assign member to roomA1 trip A
        var roomMember = new MemberRoom(roomA1, participant.Id);
        db.TripDb.MemberRooms.Add(roomMember);
        await db.TripDb.SaveChangesAsync();

        Assert.Equal(group.Id, roomMember.GroupId);


        //Act-2, Assign member to roomB1 trip A, expect throws
         Exception ex = await Assert.ThrowsAsync<PostgresException>(async ()=>
        {
            await App.AssignMemberToRoomAsync(group.Id, roomB1, participant.Id);
        });

        Assert.Contains("duplicate key value violates", ex.Message);

        //Act-3, move member from roomA1 to roomA2;
        roomMember.MoveTo(roomA2);
        await db.TripDb.SaveChangesAsync();

        await using var checkDb = App.NewDbScope();
        checkDb.AsMember(group.Id, userMember.Id, user.Id, GroupActorRole.Owner);
        roomMember =  await checkDb.TripDb.MemberRooms.AsNoTracking().Where(m=> m.GroupMemberId == participant.Id).SingleAsync();
        Assert.Equal(roomMember.RoomId, roomA2.Id);



    }

    [Fact]
    public async Task Add_group_member_without_specify_role_expect_default_role_set_to_PARTICIPANT()
    {
        var user = await App.CreateUserAsync("user@mail.com");
        var participant =new AppGroupMember() {Name = "participant", GroupRole = AppMemberRole.PARTICIPANT};
        var group  = await App.CreateAndInsertGroupAsync(user, participant);
        await using var db = App.NewDbScope();
        var q =  db.GroupDb.Members.Where(m=>m.GroupId == group.Id).AsQueryable();
        var ownerMember = await q.Where(m=> m.UserId == user.Id).FirstAsync();
        var normalMembers = await q.Where(m=>m.UserId != user.Id).ToListAsync();
        Assert.Equal(AppMemberRole.PRIMARY, ownerMember.GroupRole);
        Assert.All(normalMembers, (m)=> Assert.Equal(AppMemberRole.PARTICIPANT, m.GroupRole));

    }

    [Fact]
    public async Task Get_rooms_of_trip_not_return_rooms_from_other_trips()
    {
        await using var db = App.NewDbScope();

        var (user, group,userMember, tour, tripA, roomA1, client, _) = await InitUserGroupWithScopedTourEntities(db);
        var roomA2 = new Room("Room 2 of trip A", tripA.Id);
        var tripB = new Trip("Location trip 2", new DateOnly(), new DateOnly(), tour.Id);
        var roomB1 = new Room("Room 1 of trip B", tripB.Id);

        db.TripDb.Trips.AddRange(tripB);
        db.TripDb.Rooms.AddRange( roomA2, roomB1);
        await db.TripDb.SaveChangesAsync();

        var uri =  $"/api/Tour/{group.Id}/Trip/{tripA.Id}?PageNumber=1&PageSize=10";
        var req = new HttpRequestMessage(HttpMethod.Get, uri);
        var res = await client.SendAsync(req);
        var page = await res.Content.ReadFromJsonAsync<PageResultDto<RoomReadDto>>();
        Assert.NotNull(page);
        Assert.NotEqual(0, page.Total);
        Assert.All(page.Payload, (room)=>
        {
            var hasThisRoom =tripA.Rooms.Any(r => r.Id == room.Id);
            Assert.True(hasThisRoom, $"Room: {room.Name} not in tripA");

        });

    }
    [Fact]
    public async Task Unauthorized_user_throw_404_before_payload_check()
    {
        await using var db = App.NewDbScope();
        var (user, group, userMember, tour, trip, room, _, _) = await InitUserGroupWithScopedTourEntities(db);
        var anrUser = await App.CreateUserAsync();
        var (client, _) = await App.AuthenticatedClientAsync(anrUser);
        var anrGroup = await App.CreateAndInsertGroupAsync(anrUser);

        var uri = $"/api/Tour/{group.Id}/Trip/{trip.Id}?pageSize=9999&pageNumber=1";
        var req = new HttpRequestMessage(HttpMethod.Get, uri);
        var res = await client.SendAsync(req);

        var msg = await res.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);

    }
    [Fact]
    public async Task Unauthenticated_user_throw_401_before_payload_check()
    {
        await using var db = App.NewDbScope();
        var (user, group, userMember, tour, trip, room, authClient, cookie) = await InitUserGroupWithScopedTourEntities(db);
        var uri = $"/api/Tour/{group.Id}/Trip/{trip.Id}?pageSize=9999&pageNumber=1";
        var client = App.AnonymousClient();
        var res = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, uri));
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);

        await Task.Delay(TimeSpan.FromSeconds(6));

        res = await authClient.SendAsync(new HttpRequestMessage(HttpMethod.Get, uri));
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);

    }
    [Fact]
    public async Task Authorized_user_with_invalid_payload_throw_400()
    {
        await using var db = App.NewDbScope();
        var (user, group, userMember, tour, trip, room, client, _) = await InitUserGroupWithScopedTourEntities(db);
        var uri = $"/api/Tour/{group.Id}/Trip/{trip.Id}?pageSize=9999&pageNumber=1";
        var req = new HttpRequestMessage(HttpMethod.Get, uri);
        var res = await client.SendAsync(req);

        var msg = await res.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);

    }
    [Fact]
    public async Task Authorized_user_not_blocked_with_unscoped_route()
    {
        var user = await App.CreateUserAsync();
        var (client, _) = await App.AuthenticatedClientAsync(user);
        var uri = $"/api/Group/stat";
        var res = await client.GetAsync( uri);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);

    }

    [Fact]
    public async Task Browse_tour_filter_correct()
    {
        var user = await App.CreateUserAsync();
        var (client, _) = await App.AuthenticatedClientAsync(user);
        var group = await App.CreateAndInsertGroupAsync(user);
        await using var db = App.NewDbScope();
        db.AsMember(group.Id, group.Members[0].Id, user.Id, GroupActorRole.Owner);

        var tour1 = new Tour("tour 1");
        var tour2 = new Tour("tour 2");
        db.TripDb.Tours.AddRange(tour1, tour2);
        await db.TripDb.SaveChangesAsync();
        await db.TripDb.Tours.Where(t=> t.Id == tour1.Id).ExecuteUpdateAsync(t=> t.SetProperty(x=>x.CreatedAt, new DateTime(2026, 11, 1, 0, 0, 0,  DateTimeKind.Utc)));
        await db.TripDb.Tours.Where(t=> t.Id == tour2.Id).ExecuteUpdateAsync(t=> t.SetProperty(x=>x.CreatedAt, new DateTime(2026, 11, 10, 0, 0, 0,  DateTimeKind.Utc)));


        var dateToStr = "2026-11-05";

        var uri = $"/api/Tour/{group.Id}?pageSize=50&pageNumber=1&CreatedTo={dateToStr}";
        var res = await client.GetAsync(uri);
        var page = await res.Content.ReadFromJsonAsync<PageResultDto<TourReadDto>>(ApiHelper.JsonEnumOptions());
        Assert.NotNull(page);
        Assert.Single(page.Payload);
        Assert.Equal(tour1.Id, page.Payload[0].Id);


    }

    [Theory]
    [InlineData("dateTo", "trip1,trip2")]
    [InlineData("-dateTo", "trip2,trip1")]
    [InlineData("dateFrom", "trip2,trip1")]
    [InlineData("-dateFrom", "trip1,trip2")]
    [InlineData("location", "trip1,trip2")]
    [InlineData("-location", "trip2,trip1")]
    public async Task Browse_trips_with_sorts_correct(string sortBy, string expectedOrder)
    {
        await using var db = App.NewDbScope();
        var (user, group, userMember, tour, trip, _, client, _) = await InitUserGroupWithScopedTourEntities(db);
        var trip2 = new Trip("Location trip 2", new DateOnly(2026, 10, 28), new DateOnly(2026, 10, 31), tour.Id);
        var trip1 = new Trip("Location trip 1", new DateOnly(2026, 10, 29), new DateOnly(2026, 10, 30), tour.Id);
        db.TripDb.Trips.Remove(trip);
        db.TripDb.Trips.AddRange(trip2, trip1);

        await db.TripDb.SaveChangesAsync();

        var uri = $"/api/Tour/{group.Id}/{tour.Id}?pageSize=50&pageNumber=1&sort={sortBy}";
        var res = await client.GetAsync(uri);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var page = await res.Content.ReadFromJsonAsync<PageResultDto<TripReadDto>>();
        Assert.NotNull(page);
         if (expectedOrder == "trip2,trip1")
        {
            (trip1, trip2) = (trip2, trip1);
        }
        Assert.Collection(page.Payload,
            (trip)=> Assert.Equal(trip1.Id, trip.Id),
            (trip)=> Assert.Equal(trip2.Id, trip.Id)
        );

    }
    private async Task<(AppUser, AppGroup, AppGroupMember, Tour, Trip, Room, HttpClient, CookieContainer)> InitUserGroupWithScopedTourEntities(DbScope db, params AppGroupMember[] participants)
    {
        var user = await App.CreateUserAsync("group.owner@mail.com");
        var group = await App.CreateAndInsertGroupAsync(user, participants);
        var owerMember = group.Members.First();
        var (tour, trip, room) = TourHelper.InitTourEntities();
        db.AsMember(group.Id, owerMember.Id, user.Id, GroupActorRole.Owner);

        db.TripDb.Tours.Add(tour);
        db.TripDb.Trips.Add(trip);
        db.TripDb.Rooms.Add(room);

        await db.TripDb.SaveChangesAsync();

        var (client, cookie) = await App.AuthenticatedClientAsync(user);

        return (user, group,owerMember, tour, trip, room, client, cookie);
    }

}
