namespace UserManagement.DTOs.Internal;
public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; }
    public int RefreshTokenDays {get;set;} = 7;

    public int ShorRefreshTokenDays {get;set;} = 1;
}