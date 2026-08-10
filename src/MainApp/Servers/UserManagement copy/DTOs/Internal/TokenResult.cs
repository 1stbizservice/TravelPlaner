using UserManagement.Models.App;

namespace UserManagement.DTOs.Internal;
public class TokenResult(string AccessToken, RefreshToken RefreshToken)
{
    private string _accessToken = AccessToken;
    private string _refreshToken = RefreshToken.Token;
    private DateTime? _cookieExpiresAt = RefreshToken.IsPersistent ? RefreshToken.ExpiresAt : null;
    private string _deviceId = RefreshToken.DeviceId;

    public string AccessToken {get => this._accessToken;}
    public string RefreshToken {get => this._refreshToken;}
    public string DeviceId {get => this._deviceId;}
    public DateTime? CookieExpiresAt {get => this._cookieExpiresAt;}

};