using System.Net;
using System.Net.Http.Json;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tp.Contracts.Group;
using Tp.Cqrs.Common.Queries;
using Tp.GroupManagement.Models.Group;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.TripManagement.Models;
using Tp.UserManagement.Tests.GroupManagement;
using Tp.UserManagement.Tests.Infrastructure;
using static Tp.UserManagement.Tests.TourManagement.TourHelper;

namespace Tp.UserManagement.Tests.TourManagement;


[Collection(ApiCollection.Name)]
[Trait("Category", "TourTest")]
public class TourTest(TestFactory app): DbTestBase(app)
{
    [Fact]
    public async Task Assign_member_to_room_in_diffirent_trips_not_throw()
    {
        await using var db = App.NewDbScope();
        //Arrange, Create 2 trips, each has 1 room, same group;
        var groupId = Guid.NewGuid();

        var user = await App.CreateUserAsync("user1@mail.com");
        var group = new AppGroup() {Id = groupId, Name = "Test group", OwnerId = user.Id};
        var owner = new AppGroupMember() {GroupId = groupId, UserId = user.Id, Name = user.UserName?? "Group owner", GroupRole = Contracts.Group.AppMemberRole.PRIMARY};
        var participant = new AppGroupMember() {GroupId = groupId, Name = user.UserName?? "Participant 1", GroupRole = Contracts.Group.AppMemberRole.PARTICIPANT};
        db.AsMember(groupId, owner.Id);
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
        //Arrange, Create 2 trips, each has 1 room, same group;
        var groupId = Guid.NewGuid();

        var user = await App.CreateUserAsync("user1@mail.com");
        var group = new AppGroup() {Id = groupId, Name = "Test group", OwnerId = user.Id};
        var owner = new AppGroupMember() {GroupId = groupId, UserId = user.Id, Name = user.UserName?? "Group owner", GroupRole = Contracts.Group.AppMemberRole.PRIMARY};
        var participant = new AppGroupMember() {GroupId = groupId, Name = user.UserName?? "Participant 1", GroupRole = Contracts.Group.AppMemberRole.PARTICIPANT};
        db.AsMember(groupId, owner.Id);

        var (tour, tripA, roomA1) = InitTourEntities();
        var roomB1 = new Room("Room 2", tripA.Id);
         var roomA2 = new Room("Room 3", tripA.Id);
        db.GroupDb.Groups.Add(group);
        db.GroupDb.Members.AddRange(owner, participant);
        await db.GroupDb.SaveChangesAsync();
        db.TripDb.Tours.Add(tour);
        db.TripDb.Trips.AddRange(tripA);
        db.TripDb.Rooms.AddRange(roomA1, roomA2, roomB1);


        //Act-1, Assign member to roomA1 trip A
        var roomMember = new MemberRoom(roomA1, participant.Id);
        db.TripDb.MemberRooms.Add(roomMember);
        await db.TripDb.SaveChangesAsync();

        Assert.Equal(groupId, roomMember.GroupId);


        //Act-2, Assign member to roomB1 trip A, expect throws
         Exception ex = await Assert.ThrowsAsync<PostgresException>(async ()=>
        {
            await App.AssignMemberToRoomAsync(groupId, roomB1, participant.Id);
        });

        Assert.Contains("duplicate key value violates", ex.Message);

        //Act-3, move member from roomA1 to roomA2;
        roomMember.MoveTo(roomA2);
        await db.TripDb.SaveChangesAsync();

        await using var checkDb = App.NewDbScope();
        checkDb.AsMember(groupId, owner.Id);
        roomMember =  await checkDb.TripDb.MemberRooms.AsNoTracking().Where(m=> m.GroupMemberId == participant.Id).SingleAsync();
        Assert.Equal(roomMember.RoomId, roomA2.Id);



    }

    [Fact]
    public async Task Add_group_member_without_specify_role_expect_default_role_set_to_PARTICIPANT()
    {
        var user = await App.CreateUserAsync("user@mail.com");
        var group  = await App.CreateAndInsertGroupAsync(user, 1);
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
        var user = await App.CreateUserAsync();
        var (client, _) = await App.AuthenticatedClientAsync(user);
        var (tour, tripA, roomA1) = TourHelper.InitTourEntities();
        var roomA2 = new Room("Room 2 of trip A", tripA.Id);
        var tripB = new Trip("Location trip 2", new DateOnly(), new DateOnly(), tour.Id);
        var roomB1 = new Room("Room 1 of trip B", tripB.Id);
        var group = await App.CreateAndInsertGroupAsync(user, 0);
        db.AsMember(group.Id, group.Members[0].Id);

        db.TripDb.Tours.Add(tour);
        db.TripDb.Trips.AddRange(tripA, tripB);
        db.TripDb.Rooms.AddRange(roomA1, roomA2, roomB1);
        await db.TripDb.SaveChangesAsync();

        var uri =  $"/api/Tour/{group.Id}/Trip/{tripA.Id}?PageNumber=1&PageSize=10";
        var req = new HttpRequestMessage(HttpMethod.Get, uri);
        var res = await client.SendAsync(req);
        var page = await res.Content.ReadFromJsonAsync<PageResultDto<RoomDto>>();
        Assert.NotNull(page);

        Assert.NotEqual(0, page.Total);
        Assert.All(page.Payload, (room)=>
        {
            var hasThisRoom =tripA.Rooms.Any(r => r.Id == room.Id);
            Assert.True(hasThisRoom, $"Room: {room.Name} not in tripA");

        });


    }
    [Fact]
    public async Task Unauthorized_user_throw_before_payload_check()
    {
        await using var db = App.NewDbScope();

        var user = await App.CreateUserAsync();

        var owner = await App.CreateUserAsync("group.owner@mail.com");
        var group = await App.CreateAndInsertGroupAsync(owner, 0);
        var (tour, trip, room) = TourHelper.InitTourEntities();
        db.TripDb.Tours.Add(tour);
        db.TripDb.Trips.Add(trip);
        db.TripDb.Rooms.Add(room);
        db.AsMember(group.Id, group.Members[0].Id);
        await db.TripDb.SaveChangesAsync();

        var (client, _) = await App.AuthenticatedClientAsync(user);
        var uri = $"/api/Tour/{group.Id}/Trip/{trip.Id}?pageSize=9999&pageNumber=1";
        var req = new HttpRequestMessage(HttpMethod.Get, uri);
        var res = await client.SendAsync(req);

        var msg = await res.Content.ReadAsStringAsync();
        Console.WriteLine($"Bug: {msg}");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);

    }
}
