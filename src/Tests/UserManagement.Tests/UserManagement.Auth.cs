using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using  Tp.UserManagement.Models.App;
using Tp.Contracts;
using  Tp.UserManagement.Data;

namespace Tp.UserManagement.Tests;

public class UserManagementTest: IClassFixture<WebApplicationFactory<Program>>
{
    private const string TestEmail = "minhtq.49@gmail.com";
    private const string TestPassword = "Mtq@22222222";

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private record TokenResultDto(string AccessToken, string RefreshToken);

    public UserManagementTest(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _httpClient = factory.CreateClient();
    }

    // Tests share one fixture account across a real dev DB, so each test that cares about
    // Status pins it explicitly instead of trusting whatever a previous run left behind.
    private async Task SetUserStatusAsync(AppUserStatus status)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();
        var user = await db.Users.FirstAsync(x => x.Email == TestEmail);
        user.Status = status;
        await db.SaveChangesAsync();
    }

    // /Login only returns { accessToken, refreshToken } — deviceId is embedded in the
    // access token's "sid" claim, so the client reads it from there.
    private static string GetDeviceIdFromJwt(string jwt)
    {
        var payloadSegment = jwt.Split('.')[1];
        var padded = payloadSegment.PadRight(payloadSegment.Length + (4 - payloadSegment.Length % 4) % 4, '=');
        var bytes = Convert.FromBase64String(padded.Replace('-', '+').Replace('_', '/'));
        using var doc = JsonDocument.Parse(bytes);
        return doc.RootElement.GetProperty("sid").GetString()!;
    }

    private Task<HttpResponseMessage> RefreshAsync(string token, string deviceId)
        => _httpClient.PostAsJsonAsync("/api/user/refresh", new { token, deviceId });

    private Task<HttpResponseMessage> GetInfoAsync(string jwt)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/user/info");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
        return _httpClient.SendAsync(request);
    }

    private Task<HttpResponseMessage> LogoutAsync(string jwt, string token, string deviceId)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/user/logout")
        {
            Content = JsonContent.Create(new { token, deviceId })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
        return _httpClient.SendAsync(request);
    }

    [Fact]
    public async Task Protected_route_without_token_returns_401()
    {
        var response = await _httpClient.GetAsync("/api/user/info");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_user_with_existed_email()
    {
        var payload = new Dictionary<string,string>{
            ["email"]="minhtq.49@gmail.com",
            ["password"]="Aa@123123123",
            ["UserDisplayName"]="Minh existed"
        };
        var response = await _httpClient.PostAsJsonAsync("/api/user/register", payload);
        Console.WriteLine(await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        // When

        // Then
    }

    [Fact]
    public async Task Login_then_refresh_then_reuse_old_token_returns_403()
    {
        // Arrange — log in, capture jwt / refreshToken, and derive deviceId from the jwt's "sid" claim
        var loginResponse = await _httpClient.PostAsJsonAsync("/api/user/login", new { email = TestEmail, password = TestPassword });
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var initialTokens = await loginResponse.Content.ReadFromJsonAsync<TokenResultDto>(JsonOptions);
        Assert.NotNull(initialTokens);

        var jwt = initialTokens!.AccessToken;
        var firstRefreshToken = initialTokens.RefreshToken;
        var deviceId = GetDeviceIdFromJwt(jwt);

        Assert.False(string.IsNullOrWhiteSpace(jwt));
        Assert.False(string.IsNullOrWhiteSpace(firstRefreshToken));
        Assert.False(string.IsNullOrWhiteSpace(deviceId));

        // Act — first refresh: rotates the token, should succeed
        var refreshResponse = await RefreshAsync(firstRefreshToken, deviceId);
        var refreshBody = await refreshResponse.Content.ReadAsStringAsync();
        Assert.True(refreshResponse.StatusCode == HttpStatusCode.OK, $"Expected 200 from first refresh, got {(int)refreshResponse.StatusCode}: {refreshBody}");

        var rotatedTokens = JsonSerializer.Deserialize<TokenResultDto>(refreshBody, JsonOptions);
        Assert.NotNull(rotatedTokens);
        Assert.NotEqual(firstRefreshToken, rotatedTokens!.RefreshToken);

        // Act — reuse: replay the OLD, already-rotated refresh token on the same device
        var reuseResponse = await RefreshAsync(firstRefreshToken, deviceId);

        // Assert — reuse of a rotated token must be rejected
        Assert.Equal(HttpStatusCode.Forbidden, reuseResponse.StatusCode);
    }

    [Fact]
    public async Task Info_with_revoked_refresh_token_returns_403()
    {
        // Arrange — pin the account ACTIVE (strict policy requires it), then log in and capture jwt / refreshToken / deviceId
        await SetUserStatusAsync(AppUserStatus.ACTIVE);
        var loginResponse = await _httpClient.PostAsJsonAsync("/api/user/login", new { email = TestEmail, password = TestPassword });
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var tokens = await loginResponse.Content.ReadFromJsonAsync<TokenResultDto>(JsonOptions);
        Assert.NotNull(tokens);

        var jwt = tokens!.AccessToken;
        var refreshToken = tokens.RefreshToken;
        var deviceId = GetDeviceIdFromJwt(jwt);

        // Sanity check — a fresh, non-revoked session must pass the strict policy
        var infoBeforeLogout = await GetInfoAsync(jwt);
        Assert.Equal(HttpStatusCode.OK, infoBeforeLogout.StatusCode);

        // Act — revoke the session's refresh token via logout
        var logoutResponse = await LogoutAsync(jwt, refreshToken, deviceId);
        Assert.Equal(HttpStatusCode.OK, logoutResponse.StatusCode);

        // Assert — the same, still-unexpired jwt must now fail the strict policy, since its
        // (email, deviceId) no longer has a non-revoked refresh token backing it
        var infoAfterLogout = await GetInfoAsync(jwt);
        Assert.Equal(HttpStatusCode.Forbidden, infoAfterLogout.StatusCode);
    }

    [Fact]
    public async Task Pending_user_can_browse_but_cannot_access_info()
    {
        // Arrange — pin the account PENDING; login itself no longer gates on Status (only Refresh does)
        await SetUserStatusAsync(AppUserStatus.PENDING);
        var loginResponse = await _httpClient.PostAsJsonAsync("/api/user/login", new { email = TestEmail, password = TestPassword });
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var tokens = await loginResponse.Content.ReadFromJsonAsync<TokenResultDto>(JsonOptions);
        Assert.NotNull(tokens);
        var jwt = tokens!.AccessToken;

        // Act / Assert — soft policy only requires an authenticated (valid, signed) user
        var browseRequest = new HttpRequestMessage(HttpMethod.Get, "/api/home/browse");
        browseRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
        var browseResponse = await _httpClient.SendAsync(browseRequest);
        Assert.Equal(HttpStatusCode.OK, browseResponse.StatusCode);

        // Act / Assert — strict policy additionally requires Status == ACTIVE, which this user isn't
        var infoResponse = await GetInfoAsync(jwt);
        Assert.Equal(HttpStatusCode.Forbidden, infoResponse.StatusCode);
    }
}
