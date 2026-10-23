using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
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

    private  async Task<AppUser> CreateNewUser()
    {
        return await App.CreateUserAsync(TestUserName);
    }
    private async Task<(AppUser, HttpClient, CookieContainer)> LoginNewUser()
    {
        var user = await CreateNewUser();
        var (client, cookie) = await App.AuthenticatedClientAsync(user);
        return (user, client, cookie);
    }
    private static async Task Logout(HttpClient client)
    {
        var res = await client.PostAsync("/api/User/logout",EmptyContent);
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
        await CreateNewUser();
        // Assert
    }
    [Fact]
    public async Task Register_user_with_existed_email()
    {
        await CreateNewUser();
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
    public async Task Active_user_can_get_info()
    {
        var (user, client, cookie) = await LoginNewUser();
        var res = await client.GetAsync("/api/user/info");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Fact]
    public async Task Login_then_refresh_then_reuse_old_token_returns_401()
    {
       //Act-1: login;
        var (user, client, cookie) = await LoginNewUser();

        var refreshToken = ApiHelper.GetRefreshToken(cookie);
        Assert.False(String.IsNullOrEmpty(refreshToken));

        //Act-2: rotate
        var res = await client.PostAsync("api/User/Refresh", EmptyContent);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);

        //Act-3: wait for 10s grace, then reuse
        await Task.Delay(TimeSpan.FromSeconds(10));
        client = App.AnonymousClient();
        var req = new HttpRequestMessage(HttpMethod.Post, "api/User/Refresh");

        req.Headers.Add("Cookie", $"{CookieConstants.REFRESH_TOKEN_KEY}={refreshToken}");
        res = await client.SendAsync(req);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Info_with_revoked_refresh_token_returns_401()
    {
        var (user, client, tokens) = await LoginNewUser();
        var status = user.Status;
        Assert.Equal(AppUserStatus.ACTIVE, status);
        var accessToken = ApiHelper.GetAccessToken(tokens);
        await Logout(client);
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/user/info");
        req.Headers.Add("Cookie", $"{CookieConstants.ACCESS_TOKEN_KEY}={accessToken}");
        var res = await client.SendAsync(req);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);

    }
    [Fact]
    public async Task Inactive_user_gets_403_on_strict_endpoint()
    {
        var user = await  App.CreateUserAsync(TestUserName, active: false);
        var (client, _) = await App.AuthenticatedClientAsync(user);
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/user/info");
        var res = await client.SendAsync(req);
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);

    }

    [Fact]
    public async Task Logout_revokes_session_then_refresh_returns_401()
    {
        var (user, client, cookies) = await LoginNewUser();
        var refreshToken = ApiHelper.GetRefreshToken(cookies);
        Assert.False(String.IsNullOrEmpty(refreshToken));

         await Logout(client);

         var req = new HttpRequestMessage(HttpMethod.Post, "/api/User/Refresh");
        req.Headers.Add("Cookie", $"{CookieConstants.REFRESH_TOKEN_KEY}={refreshToken}");

        var res = await client.SendAsync(req);
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);





    }


}