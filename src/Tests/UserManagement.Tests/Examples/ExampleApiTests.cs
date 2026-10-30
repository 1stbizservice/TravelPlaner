using System.Net;
using Tp.UserManagement.Tests.Infrastructure;
using Tp.Contracts;
namespace Tp.UserManagement.Tests.Examples;

[Collection(ApiCollection.Name)]
public class ExampleApiTests(TestFactory app) : DbTestBase(app)
{

    [Fact]
    public async Task Member_can_read_own_group_tour_stats()
    {
        // Arrange — only the data this test is about
        var alice = await App.CreateUserAsync("alice@test.local");
        var group = await App.CreateAndInsertGroupAsync(owner: alice, 1);
        var (client, _)= await App.AuthenticatedClientAsync(alice);

        Assert.Equal(group.OwnerId, alice.Id);
        var groupHaveMemberAlice = group.Members.Any(m=> m.UserId == alice.Id && m.GroupRole == AppMemberRole.PRIMARY);
        Assert.True(groupHaveMemberAlice);

        // Act — one HTTP call, exactly like the Angular client makes it
        var res = await client.GetAsync($"/api/Tour/{group.Id}/Stat");

        // // Assert — status first; then the body if it matters
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }


}
