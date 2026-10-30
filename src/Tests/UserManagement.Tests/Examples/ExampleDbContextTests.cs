using Newtonsoft.Json;
using Npgsql;
using Tp.UserManagement.Models.App;
using Tp.UserManagement.Tests.Infrastructure;
using Tp.Contracts;
using Tp.GroupManagement.Models.Group;

namespace Tp.UserManagement.Tests.Examples;

[Collection(ApiCollection.Name)]
public class ExampleDbContextTests(TestFactory app) : DbTestBase(app)
{
    private const string Pending = "TODO(TP-47): un-skip once TestAuth + TestData helpers are implemented";
    [Fact]
    public async Task Create_new_group_without_error()
    {
        var participant = new AppGroupMember() {Name = "Participant", GroupRole = AppMemberRole.PARTICIPANT};
        var result = await App.CreateAndInsertGroupAsync(new AppUser() {Id = 1}, participant);
        var ownerIsPrimary = result.Members.Any(m=> m.GroupRole == AppMemberRole.PRIMARY && m.UserId == 1);
        var notOwnerIsParticipant =  result.Members.Any(m=> m.GroupRole == AppMemberRole.PARTICIPANT && m.UserId != 1);
        Assert.True(ownerIsPrimary);
        Assert.True(notOwnerIsParticipant);


    }
    [Fact]
    public async Task Create_new_tour_without_error()
    {
        var groupId = Guid.NewGuid();
        var tourId = await App.InsertTourAsync(groupId, 1);
        Assert.True(tourId != Guid.Empty);

    }
     [Fact]
    public async Task Create_new_trip_without_error()
    {
        var groupId = Guid.NewGuid();
        var tourId =  await App.InsertTourAsync(groupId, 1);
        var tripId = await App.InsertTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
                Assert.True(tripId != Guid.Empty);

    }
      [Fact]
    public async Task Create_new_room_without_error()
    {
        var groupId = Guid.NewGuid();
                var tourId =  await App.InsertTourAsync(groupId, 1);
         var tripId = await App.InsertTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
                Assert.True(tripId != Guid.Empty);
        var roomId =  await App.InsertRoomAsync(groupId, tripId, "Test trip");
                Assert.True(roomId != Guid.Empty);
    }



}
