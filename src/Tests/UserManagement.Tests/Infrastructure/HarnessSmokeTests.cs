// [Claude.Agent] TP-47 template. These two run for real (no Skip): they prove the harness itself works.
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace Tp.UserManagement.Tests.Infrastructure;

[Collection(ApiCollection.Name)]
public class HarnessSmokeTests(TpApiFactory app) : DbTestBase(app)
{
    [Fact]
    public async Task App_boots_against_the_container_and_all_three_dbcontexts_are_migrated()
    {
        await using var db = App.NewDbScope();


        Assert.Empty(await db.UserDb .Database.GetPendingMigrationsAsync());
        Assert.Empty(await db.GroupDb .Database.GetPendingMigrationsAsync());
        Assert.Empty(await db.TripDb.Database.GetPendingMigrationsAsync());

        // Proves we're NOT on your dev database.
        Assert.Contains("travelplaner_test", db.UserDb.Database.GetConnectionString());
    }

    [Fact]
    public async Task Protected_route_without_token_returns_401()
    {
        var res = await App.AnonymousClient().GetAsync("/api/user/info");

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }
}
