// [Claude.Agent] TP-47 template — PATTERN for API tests (auth, MediatR pipeline, group rules).
// Copy this shape for TP-20 / TP-26 / TP-27 tests on their own branches, then delete this file.
using System.Net;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.Examples;

[Collection(ApiCollection.Name)]
public class ExampleApiTests(TpApiFactory app) : DbTestBase(app)
{
    private const string Pending = "TODO(TP-47): un-skip once TestAuth + TestData helpers are implemented";

    // [Fact]
    // public async Task Create_member_and_can_login()
    // {
    //     // Arrange — only the data this test is about
    //     var alice = await App.CreateUserAsync("alice@test.local");
    //     var client = await App.ClientForAsync(alice);
    // }
    [Fact]
    public async Task Member_can_read_own_group_tour_stats()
    {
        // Arrange — only the data this test is about
        var alice = await App.CreateUserAsync("alice@test.local");
        var group = await App.CreateGroupAsync(owner: alice, 1);
        var client = await App.ClientForAsync(alice);

        Assert.Equal(group.OwnerId, alice.Id);
        var groupHaveMemberAlice = group.Members.Any(m=> m.UserId == alice.Id && m.GroupRole == Contracts.Group.AppMemberRole.PRIMARY);
        Assert.True(groupHaveMemberAlice);

        // Act — one HTTP call, exactly like the Angular client makes it
        var res = await client.GetAsync($"/api/Tour/{group.Id}/Stat");

        // // Assert — status first; then the body if it matters
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Fact(Skip = Pending)]
    public async Task Non_member_cannot_read_another_groups_tour_stats()
    {
        // TODO(Minh): this is the TP-20 case — write it on the TP-20 branch, named TP20_...
        // Arrange: alice owns a group; bob is a user with NO membership.
        // Act:     bob's client → GET /api/Tour/{group.Id}/Stat
        // Assert:  not 200 today; tighten to 404 when TP-26 lands.
        await Task.CompletedTask;
        throw new NotImplementedException();
    }
}
