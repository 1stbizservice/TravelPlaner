// [Claude.Agent] TP-47 template — PATTERN for DbContext-level tests (keys, defaults, interceptors).
// Copy this shape for TP-21 (TP-49) / TP-22 / TP-24 tests on their own branches, then delete this file.
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.Examples;

[Collection(ApiCollection.Name)]
public class ExampleDbContextTests(TpApiFactory app) : DbTestBase(app)
{
    private const string Pending = "TODO(TP-47): un-skip once TestAuth + TestData helpers are implemented";
    [Fact]
    public async Task Create_new_group_without_error()
    {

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
