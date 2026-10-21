// [Claude.Agent] TP-47 template — PATTERN for DbContext-level tests (keys, defaults, interceptors).
// Copy this shape for TP-21 (TP-49) / TP-22 / TP-24 tests on their own branches, then delete this file.
using Newtonsoft.Json;
using Npgsql;
using Tp.UserManagement.Models.App;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.Examples;

[Collection(ApiCollection.Name)]
public class ExampleDbContextTests(TpApiFactory app) : DbTestBase(app)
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
        var tourId = await App.CreateTourAsync(groupId, 1);
        Assert.True(tourId != Guid.Empty);

    }
     [Fact]
    public async Task Create_new_trip_without_error()
    {
        var groupId = Guid.NewGuid();
        var tourId =  await App.CreateTourAsync(groupId, 1);
        var tripId = await App.CreateTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
                Assert.True(tripId != Guid.Empty);

    }
      [Fact]
    public async Task Create_new_room_without_error()
    {
        var groupId = Guid.NewGuid();
                var tourId =  await App.CreateTourAsync(groupId, 1);
         var tripId = await App.CreateTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
                Assert.True(tripId != Guid.Empty);
        var roomId =  await App.CreateRoomAsync(groupId, tripId, "Test trip");
                Assert.True(roomId != Guid.Empty);
    }
    [Fact]
    public async Task Assign_member_to_room_without_error()
    {
        var groupId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
                var tourId =  await App.CreateTourAsync(groupId, 1);
         var tripId = await App.CreateTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
                Assert.True(tripId != Guid.Empty);
        var roomId =  await App.CreateRoomAsync(groupId, tripId, "Test trip");
                Assert.True(roomId != Guid.Empty);
        await App.AssignMemberToRoomAsync(groupId, roomId, memberId);
    }
     [Fact]
    public async Task Assign_member_to_2_room_cause_constraint_violation()
    {
        var groupId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
                var tourId =  await App.CreateTourAsync(groupId, 1);
         var tripId = await App.CreateTripAsync(groupId, tourId, new DateTime(2026, 10, 20), new DateTime(2026, 10, 22));
                Assert.True(tripId != Guid.Empty);
        var room1Id =  await App.CreateRoomAsync(groupId, tripId, "Room 1");
                Assert.True(room1Id != Guid.Empty);
        await App.AssignMemberToRoomAsync(groupId, room1Id, memberId);
        var room2Id = await App.CreateRoomAsync(groupId, tripId, "Room 2");
                Assert.True(room2Id != Guid.Empty);
        Assert.NotEqual(room1Id, room2Id);
        var e = await Assert.ThrowsAnyAsync<PostgresException>(async () =>
        {
            await App.AssignMemberToRoomAsync(groupId, room2Id, memberId);

        });
        Console.WriteLine(e.Detail);
        Console.WriteLine(e.GetType());
    }





    [Fact(Skip = Pending)]
    public async Task Saved_value_is_read_back_from_the_database_not_the_change_tracker()
    {
        // Pattern: WRITE in one scope, READ in a fresh scope.
        // TODO(Minh), e.g. the TP-24 case:
        // 1. var owner = await App.CreateUserAsync("owner@test.local");
        // 2. await using (var write = App.NewDbScope()) { add an AppGroupMember with GroupRole = PRIMARY; SaveChangesAsync }
        // 3. await using (var read = App.NewDbScope()) { load the row with AsNoTracking() }
        // 4. Assert.Equal(AppMemberRole.PRIMARY, loaded.GroupRole);
        await Task.CompletedTask;
        throw new NotImplementedException();
    }

    [Fact(Skip = Pending)]
    public async Task Database_rejects_a_row_that_breaks_a_unique_rule()
    {
        // Pattern for constraint tests (TP-22: one room per member per trip):
        // Arrange: group + tour + ONE trip with two rooms; member M already in room 1.
        // Act:     var ex = await Assert.ThrowsAnyAsync<Exception>(() => App.AssignMemberToRoomAsync(group.Id, room2, m));
        // Assert:  Assert.Equal("23505", (ex as Npgsql.PostgresException ?? ex.InnerException as Npgsql.PostgresException)?.SqlState);
        //          (23505 = unique_violation; with EF you get DbUpdateException → InnerException is the PostgresException)
        // Also write the "allowed" twin: same member in rooms of two DIFFERENT trips → no exception.
        await Task.CompletedTask;
        throw new NotImplementedException();
    }

    [Fact(Skip = Pending)]
    public async Task Interceptor_stamps_group_id_on_async_save()
    {
        // Pattern for interceptor tests (TP-21 → TP-49):
        // await using var db = App.NewDbScope().AsMember(group.Id, group.OwnerMemberId);
        // add a group-scoped entity WITHOUT GroupId → await db.TripDb.SaveChangesAsync()
        // read back in a fresh scope → Assert.Equal(group.Id, saved.GroupId)
        // NB: today this should FAIL on main — the TP-21 fix never landed (see PR #3 comment).
        await Task.CompletedTask;
        throw new NotImplementedException();
    }
}
