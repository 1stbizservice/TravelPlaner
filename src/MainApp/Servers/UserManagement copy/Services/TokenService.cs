
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Unicode;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using UserManagement.Data;
using UserManagement.DTOs.Internal;
using UserManagement.Models.App;
using UserManagement.Services.Handler;

namespace UserManagement.Services;
public interface ITokenService
{
    public (string Token, string DeviceId) CreateAccessToken(AppUser user, IEnumerable<string> roles, string? deviceId=null);
    public RefreshToken CreateRefreshToken(AppUser user, string deviceId, bool isPersistent);
}
public class TokenService(IOptions<JwtSettings> jwtSettings): ITokenService
{
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;

    public (string Token, string DeviceId) CreateAccessToken(AppUser user, IEnumerable<string> roles, string? deviceId=null)
    {

        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);
        deviceId = deviceId ?? Guid.NewGuid().ToString();
        var claims = new List<Claim>()
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Name, user.DisplayName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new (JwtRegisteredClaimNames.Sid, deviceId),
            new ("Status", user.Status.ToString()),
            new ("Tier", user.Tier.ToString()),
        };
        claims.AddRange(roles.Select(x=>new Claim("Role", x)));
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var descriptor = new SecurityTokenDescriptor()
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = credentials,

        };
        var handler = new JsonWebTokenHandler();
        var token = handler.CreateToken(descriptor);
        return (token, deviceId);
    }
    public RefreshToken CreateRefreshToken(AppUser user, string deviceId, bool isPersistent)
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        var now = DateTime.UtcNow;
        return new RefreshToken()
        {
            Token = Convert.ToBase64String(bytes),
            UserId = user.Id, CreatedAt = now,
            ExpiresAt =  now.AddDays(isPersistent ?  _jwtSettings.RefreshTokenDays : _jwtSettings.ShorRefreshTokenDays),
            DeviceId = deviceId,
            IsPersistent = isPersistent
        };
    }



}