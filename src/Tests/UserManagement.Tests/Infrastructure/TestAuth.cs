// [Claude.Agent] TP-47 template. Signatures are the contract the tests use; Minh writes the bodies.
using System.Net;
using System.Net.Http.Json;
using Docker.DotNet.Handler.Abstractions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Tp.Contracts.Group;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.Tests.Infrastructure;


/// <summary>Users and logged-in HTTP clients — no Postman, no copied JWTs.</summary>
public static class TestAuth
{
    public const string DefaultPassword = "Test@12345678";

    /// <summary>Creates an ACTIVE, email-confirmed user straight through UserManager (no HTTP, no email flow).</summary>
    public static async Task<AppUser> CreateUserAsync(this TpApiFactory app, string email, string password = DefaultPassword, bool active = true, AppMemberRole role = AppMemberRole.PARTICIPANT)
    {
        // TODO(TP-47):
        // 1. await using var db = app.NewDbScope();
        // 2. var user = new AppUser { Email = email, UserName = email, DisplayName = email,
        //                             EmailConfirmed = true, Status = AppUserStatus.ACTIVE };
        //    (AppUserStatus.PENDING is the enum default; ActiveUserHandler / STRICT policy need ACTIVE.)
        // 3. var result = await db.UserManager.CreateAsync(user, password);
        //    if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        // 4. await db.UserManager.AddToRoleAsync(user, "<role>");
        //    SignInUserPasswordHandler calls roles.First(), so a user with no role can't log in.
        //    Which role to use is your call (see the TP-24 review: CreateUserHandler gives everyone "PRIMARY").
        // 5. return new TestUser(user.Id, email, password);
        await using var db = app.NewDbScope();
        var  user = new AppUser() { EmailConfirmed = true, DisplayName = "Test user", UserName=email, Tier = Contracts.UserTier.BASIC, Email = email, Status = active ? Contracts.AppUserStatus.ACTIVE : Contracts.AppUserStatus.PENDING};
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
    public static async Task<HttpClient> ClientForAsync(this TpApiFactory app, AppUser user,  string password = DefaultPassword)
    {
        // TODO(TP-47):
        // 1. var client = app.CreateClient();
        // 2. var res = await client.PostAsJsonAsync("/api/user/login", new { email = user.Email, password = user.Password });
        //    res.EnsureSuccessStatusCode();
        // 3. read { accessToken, refreshToken } (see TokenResultDto in UserManagement.Auth.cs)
        // 4. client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        //    (JwtBearerService only falls back to the cookie when there is no Authorization header.)
        // Note: JwtSettings:ExpiryMinutes is 2 in appsettings.Development.json — create the client inside each test.


        var client = app.CreateClient(
        //     new WebApplicationFactoryClientOptions()
        // {
        //     BaseAddress = new Uri("https://localhost"),
        //     HandleCookies = true,
        // }
        );

        var res = await client.PostAsJsonAsync("/api/user/login", new { email = user.Email, password =  password});
        res.EnsureSuccessStatusCode();




        return client;

    }

    /// <summary>A client with no token — for "must return 401" tests.</summary>
    public static HttpClient AnonymousClient(this TpApiFactory app) => app.CreateClient();
}
