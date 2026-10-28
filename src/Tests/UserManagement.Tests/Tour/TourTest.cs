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
        var group = await App.CreateGroupAsync(user, 2);
        var participant = group.Members.Where(m=> m.UserId != user.Id).First();
        var (tour, tripA, roomA1) = InitTourEntities();
        var tripB = new Trip("Location trip 2", new DateOnly(), new DateOnly(), tour.Id);
        var roomB1 = new Room("Room 2", tripB.Id);
        db.TripDb.Tours.Add(tour);
        db.TripDb.Trips.AddRange(tripA, tripB);
        db.TripDb.Rooms.AddRange(roomA1, roomB1);

        await db.TripDb.SaveChangesAsync();



    }
}
