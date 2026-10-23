using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Tp.UserManagement.Models.App;
using Tp.UserManagement.Services;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.User;

[Collection(ApiCollection.Name)]
[Trait("Category", "AuthTest")]
public class AuthTest(TestFactory app) : DbTestBase(app)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly string TestUserName = "user1@mail.com";

    private static readonly HttpContent EmptyContent =  JsonContent.Create("");

    private static async Task Logout(HttpClient client)
    {
        var res = await client.PostAsync("/api/user/logout",EmptyContent);
        res.EnsureSuccessStatusCode();
    }
    [Fact]
    public async Task Protected_route_without_token_returns_401()
    {
        var client = App.AnonymousClient();
        var res = await client.GetAsync("/api/user/info");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }
    [Fact]
    public async Task Create_new_user_without_error()
    {
        await App.CreateUserAsync(TestUserName);
        // Assert
    }
    [Fact]
    public async Task Register_user_with_existed_email()
    {
        await App.CreateUserAsync(TestUserName);

        var payload = new Dictionary<string,string>{
            ["Email"]=TestUserName,
            ["Password"]="Aa@123123123",
            ["DisplayName"]="Minh existed"
        };
        var client = App.AnonymousClient();
        var response = await client.PostAsJsonAsync("/api/user/register", payload);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    [Fact]
    public async Task Login_then_refresh_then_reuse_old_token_returns_403()
    {
        var user = new AppUser() {Email = TestUserName};
        await App.CreateUserAsync(TestUserName);
        //Act-1: login
        var (client, cookie) = await App.AuthenticatedClientAsync(user);
        var res = await client.GetAsync("/api/user/info");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);

        var refreshToken = ApiHelper.GetRefreshToken(cookie);
        Assert.False(String.IsNullOrEmpty(refreshToken));

        //Act-2: rotate
        res = await client.PostAsync(CookieConstants.REFRESH_TOKEN_PATH, EmptyContent);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);

        //Act-3: wait for 10s grace, then reuse
        await Task.Delay(TimeSpan.FromSeconds(10));
        client = App.AnonymousClient();
        var req = new HttpRequestMessage(HttpMethod.Post, CookieConstants.REFRESH_TOKEN_PATH);

        req.Headers.Add("Cookie", $"{CookieConstants.REFRESH_TOKEN_KEY}={refreshToken}");
        res = await client.SendAsync(req);

        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);

    }

}