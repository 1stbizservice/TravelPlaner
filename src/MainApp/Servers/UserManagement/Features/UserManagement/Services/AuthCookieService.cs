using Tp.AuthenScheme;
using Tp.AuthenScheme.Services;

namespace Tp.UserManagement.Services;

public class CookieTokenProvider : IAccessTokenProvider
{
    public string? Resolve(HttpContext context)
    {

        return context.Request.Cookies.TryGetValue(CookieConstants.ACCESS_TOKEN_KEY, out string? token) ? token : "";
    }
}
public class AuthCookieService(IHttpContextAccessor http)
{

    private readonly IHttpContextAccessor _http = http;

    private HttpContext Ctx =>
        _http.HttpContext ?? throw new InvalidOperationException("No active HttpContext.");

    public void ClearAllCookies(DateTime? expiredTime)
    {
        var refreshCookieOptions = new CookieOptions(CookieConstants.RefreshCookieOptions) { Expires = expiredTime };
        var accessCookieOptions =  new CookieOptions(CookieConstants.AccessCookieOptions);
        Ctx.Response.Cookies.Delete(CookieConstants.ACCESS_TOKEN_KEY, accessCookieOptions);
        Ctx.Response.Cookies.Delete(CookieConstants.REFRESH_TOKEN_KEY, refreshCookieOptions);    }
    public void SetTokenPair(string Access,string Refresh, string DeviceID, DateTime? PersistentTime)
    {
        SetRefreshTokenCookie(Refresh, DeviceID, PersistentTime);
        SetAccessTokenCookie(Access);
    }

    private void SetRefreshTokenCookie(string token, string deviceId, DateTime? expiredTime)
    {
        var refreshCookieOptions = new CookieOptions(CookieConstants.RefreshCookieOptions) { Expires = expiredTime };
        Console.WriteLine($"debug {expiredTime}");

        Ctx.Response.Cookies.Append(CookieConstants.REFRESH_TOKEN_KEY, token, refreshCookieOptions);
    }
    private void SetAccessTokenCookie(string token)
    {
        var accessCookieOptions =  new CookieOptions(CookieConstants.AccessCookieOptions);
        Ctx.Response.Cookies.Append(CookieConstants.ACCESS_TOKEN_KEY, token, accessCookieOptions);
    }


    public string GetRefreshTokenFromCookie()
    {
        return GetStringFromCookie(CookieConstants.REFRESH_TOKEN_KEY);
    }
    public string GetAccessTokenFromCookie()
    {
        return GetStringFromCookie(CookieConstants.ACCESS_TOKEN_KEY);
    }


    private string GetStringFromCookie(string key)
    {
        return Ctx.Request.Cookies.TryGetValue(key, out var value) ? value : "";
    }
}



public static class CookieConstants
{
    public const string REFRESH_TOKEN_KEY = "refresh_token";
    public const string ACCESS_TOKEN_KEY = "access_token";
    public const string REFRESH_TOKEN_PATH = "/api/User/";
    public const string API_PATH = "/api";

    public static readonly CookieOptions AccessCookieOptions = new()
    {
        HttpOnly=true,
        Secure=true,
        SameSite=SameSiteMode.Strict,
        Path=API_PATH
    };
    public static readonly CookieOptions RefreshCookieOptions = new()
    {
        HttpOnly=true,
        Secure=true,
        SameSite=SameSiteMode.Strict,
        Path=REFRESH_TOKEN_PATH
    };
}