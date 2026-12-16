// [Claude.Agent] TP-47 template. Signatures are the contract the tests use; Minh writes the bodies.
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Docker.DotNet.Handler.Abstractions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Tp.Contracts;
using Tp.Policies;
using Tp.UserManagement.Models.App;
using Tp.UserManagement.Services;

namespace Tp.UserManagement.Tests.Infrastructure;


/// <summary>Users and logged-in HTTP clients — no Postman, no copied JWTs.</summary>
public static class ApiHelper
{
    public const string DefaultPassword = "Test@12345678";

    /// <summary>Creates an ACTIVE, email-confirmed user straight through UserManager (no HTTP, no email flow).</summary>
    public static async Task<AppUser> CreateUserAsync(this TestFactory app, string email = "user@mail.com", string password = DefaultPassword, bool active = true, AppMemberRole role = AppMemberRole.PARTICIPANT, UserTier tier = UserTier.BASIC, string name = "Test user")
    {

        await using var db = app.NewDbScope();
        var  user = new AppUser() { EmailConfirmed = true, DisplayName = name, UserName=email, Tier = tier, Email = email, Status = active ? Contracts.AppUserStatus.ACTIVE : Contracts.AppUserStatus.PENDING};
        var userResult = await db.UserManager.CreateAsync(user, password);
        if (!userResult.Succeeded) throw new InvalidOperationException(string.Join(", ", userResult.Errors.Select(e => e.Description)));
        userResult =  await db.UserManager.AddToRoleAsync(user, role.ToString());
        if (!userResult.Succeeded) throw new InvalidOperationException(string.Join(", ", userResult.Errors.Select(e => e.Description)));
        return user;

    }

    /// <summary>
    /// An HttpClient logged in as <paramref name="user"/>. Logs in through the real endpoint, so the
    /// refresh-token row that the STRICT policy (ActiveUserHandler) looks for exists too.
    /// </summary>
    public static async Task<(HttpClient, CookieContainer)> AuthenticatedClientAsync(this TestFactory app, AppUser user,  string password = DefaultPassword)
    {
        // TODO(TP-47):
        // 1. var client = app.CreateClient();
        // 2. var res = await client.PostAsJsonAsync("/api/user/login", new { email = user.Email, password = user.Password });
        //    res.EnsureSuccessStatusCode();
        // 3. read { accessToken, refreshToken } (see TokenResultDto in UserManagement.Auth.cs)
        // 4. client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        //    (JwtBearerService only falls back to the cookie when there is no Authorization header.)
        // Note: JwtSettings:ExpiryMinutes is 2 in appsettings.Development.json — create the client inside each test.

        var cookiesContainer = new CookieContainer();

        var client = app.CreateDefaultClient(
            new Uri("https://localhost"),
            new RedirectHandler(),
            new CookieContainerHandler(cookiesContainer)
        );
        var res = await client.PostAsJsonAsync("/api/user/login", new {
            Email = user.Email,
            Password =  password,
            DeviceType = DeviceType.BROWSER,
            Remember = false
            });
            //DeviceType DeviceType, string Email, string Password, bool Remember

        res.EnsureSuccessStatusCode();

        return (client, cookiesContainer);

    }
    public static string? GetAccessToken(CookieContainer cookieContainer)
    {
        return cookieContainer.GetAllCookies()[CookieConstants.ACCESS_TOKEN_KEY]?.Value;
    }
     public static string? GetRefreshToken(CookieContainer cookieContainer)
    {
        return cookieContainer.GetAllCookies()[CookieConstants.REFRESH_TOKEN_KEY]?.Value;
    }


    /// <summary>A client with no token — for "must return 401" tests.</summary>
    public static HttpClient AnonymousClient(this TestFactory app) => app.CreateClient(new WebApplicationFactoryClientOptions()
    {
        HandleCookies = false
    });

    public static JsonSerializerOptions JsonEnumOptions()
    {
        var opt =  new JsonSerializerOptions()
        {
             PropertyNameCaseInsensitive = true

        };
        opt.Converters.Add(new JsonStringEnumConverter());
        return opt;
    }

    /// <summary>
    /// Releases all requests at the same moment and returns their status codes in request order.
    /// Run race tests in a loop: one lucky ordering proves nothing.
    /// </summary>
    public static async Task<HttpStatusCode[]> FireTogetherAsync(params Func<Task<HttpResponseMessage>>[] requests)
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var running = requests.Select(async send =>
        {
            await gate.Task;
            using var res = await send();
            return res.StatusCode;
        }).ToArray();
        gate.SetResult();
        return await Task.WhenAll(running);
    }
}
