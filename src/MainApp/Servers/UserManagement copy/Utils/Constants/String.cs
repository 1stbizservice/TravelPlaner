namespace UserManagement.Utils.Constants;

public static class Policies
{
    public const string STRICT = "Strict";
    public const string SOFT = "Soft";
    public const string CORS_CLIENT_DEV = "AllowClientDev";
}
public static class Cookies
{
    public const string REFRESH_TOKEN_KEY = "refresh_token";
    public const string ACCESS_TOKEN_KEY = "access_token";
    public const string DEVICE_ID_KEY = "device_id";
    public const string REFRESH_TOKEN_PATH = "/api/User/Refresh";
    public const string API_PATH = "/api/User";
}