using Dapper;
using Microsoft.EntityFrameworkCore;
using Tp.GroupManagement.Models.Group;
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
        var groupId = GroupScopedTest.SetNewGroupScope(db);
        var user = await App.CreateUserAsync("user1@mail.com");
        var group = new AppGroup() {Name = "Test group", OwnerId = user.Id};
        var owner = new AppGroupMember() {UserId = user.Id, Name = user.UserName?? "Group owner", GroupRole = Contracts.Group.AppMemberRole.PRIMARY};
        var participant = new AppGroupMember() { Name = user.UserName?? "Participant 1", GroupRole = Contracts.Group.AppMemberRole.PARTICIPANT};


        var (tour, tripA, roomA1) = InitTourEntities();
        var tripB = new Trip("Location trip 2", new DateOnly(), new DateOnly(), tour.Id);
        var roomB1 = new Room("Room 2", tripB.Id);
        db.GroupDb.Groups.Add(group);
        db.GroupDb.Members.AddRange(owner, participant);
        db.TripDb.Tours.Add(tour);
        db.TripDb.Trips.AddRange(tripA, tripB);
        db.TripDb.Rooms.AddRange(roomA1, roomB1);
        await db.TripDb.SaveChangesAsync();

        //Act-1, Assign participant to room 1 trip A
        var rows = await  App.AssignMemberToRoomAsync(groupId, roomA1.Id, participant.Id);
        Assert.Equal(1, rows);
        //Act-2, Assign  participant to room 1 trip B
        rows = await App.AssignMemberToRoomAsync(groupId, roomB1.Id, participant.Id);
        Assert.Equal(1, rows);

        await using var dbCheck = App.NewDbScope();
        dbCheck.AsMember(groupId, owner.Id);
        var roomMembers = await dbCheck.TripDb.MemberRooms.Where(r=> r.GroupMemberId == participant.Id).ToListAsync();
        Assert.Equal(2, roomMembers.Count);

    }
}
