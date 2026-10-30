using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;

namespace Tp.AuthenScheme.Services;

public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public double ExpiryMinutes { get; set; }
    public double RefreshTokenDays {get;set;} = 7;

    public double ShorRefreshTokenDays {get;set;} = 1;
}

public class JwtTokenService(IOptions<JwtSettings> jwtSettings)
{
    private JwtSettings _jwtSettings = jwtSettings.Value;
    public DateTime RefreshExpireDay(bool isPersistent)
    {
        return DateTime.UtcNow.AddDays(isPersistent ? _jwtSettings.RefreshTokenDays : _jwtSettings.ShorRefreshTokenDays);
    }
    public SecurityTokenDescriptor GetTokenDescriptor(string sub, string email, string name, string role, string deviceId, Dictionary<string, string> extra)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
         var claims = new List<Claim>()
        {
            new(JwtRegisteredClaimNames.Sub, sub),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Name, name),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Sid, deviceId),
            new("Role",role),
        };
        foreach(var pair in extra)
        {
            claims.Add(new Claim(pair.Key, pair.Value));
        }
        return  new SecurityTokenDescriptor()
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = credentials,

        };
    }
    public TokenValidationParameters GetTokenValidation()
    {
        return new TokenValidationParameters()
           {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key)),
                ClockSkew = TimeSpan.Zero,
                NameClaimType = JwtRegisteredClaimNames.Name,
                RoleClaimType = "Role",
                ValidateTokenReplay = true
           };
    }

}