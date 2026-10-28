using Newtonsoft.Json;
using Npgsql;
using Tp.UserManagement.Models.App;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.Examples;

[Collection(ApiCollection.Name)]
public class ExampleDbContextTests(TestFactory app) : DbTestBase(app)
{
    private const string Pending = "TODO(TP-47): un-skip once TestAuth + TestData helpers are implemented";
    [Fact]
    public async Task Create_new_group_without_error()
    {
        var result = await App.CreateGroupAsync(new AppUser() {Id = 1}, 2);
        var ownerIsPrimary = result.Members.Any(m=> m.GroupRole == Contracts.Group.AppMemberRole.PRIMARY && m.UserId == 1);
        var notOwnerIsParticipant =  result.Members.Any(m=> m.GroupRole == Contracts.Group.AppMemberRole.PARTICIPANT && m.UserId != 1);
        Assert.True(ownerIsPrimary);
        Assert.True(notOwnerIsParticipant);


    }
    [Fact]
    public async Task Create_new_tour_without_error()
    {
        var groupId = Guid.NewGuid();
<<<<<<< HEAD
        var tourId = await App.InsertTourAsync(groupId, 1);
=======
        var tourId = await App.CreateTourAsync(groupId, 1);
>>>>>>> main
        Assert.True(tourId != Guid.Empty);

    }
     [Fact]
    public async Task Create_new_trip_without_error()
    {
        var groupId = Guid.NewGuid();
<<<<<<< HEAD
        var tourId =  await App.InsertTourAsync(groupId, 1);
        var tripId = await App.InsertTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
=======
        var tourId =  await App.CreateTourAsync(groupId, 1);
        var tripId = await App.CreateTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
>>>>>>> main
                Assert.True(tripId != Guid.Empty);

    }
      [Fact]
    public async Task Create_new_room_without_error()
    {
        var groupId = Guid.NewGuid();
<<<<<<< HEAD
                var tourId =  await App.InsertTourAsync(groupId, 1);
         var tripId = await App.InsertTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
                Assert.True(tripId != Guid.Empty);
        var roomId =  await App.InsertRoomAsync(groupId, tripId, "Test trip");
=======
                var tourId =  await App.CreateTourAsync(groupId, 1);
         var tripId = await App.CreateTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
                Assert.True(tripId != Guid.Empty);
        var roomId =  await App.CreateRoomAsync(groupId, tripId, "Test trip");
>>>>>>> main
                Assert.True(roomId != Guid.Empty);
    }
    [Fact]
    public async Task Assign_member_to_room_without_error()
    {
        var groupId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
<<<<<<< HEAD
                var tourId =  await App.InsertTourAsync(groupId, 1);
         var tripId = await App.InsertTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
                Assert.True(tripId != Guid.Empty);
        var roomId =  await App.InsertRoomAsync(groupId, tripId, "Test trip");
=======
                var tourId =  await App.CreateTourAsync(groupId, 1);
         var tripId = await App.CreateTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
                Assert.True(tripId != Guid.Empty);
        var roomId =  await App.CreateRoomAsync(groupId, tripId, "Test trip");
>>>>>>> main
                Assert.True(roomId != Guid.Empty);
        await App.AssignMemberToRoomAsync(groupId, roomId, memberId);
    }


}
