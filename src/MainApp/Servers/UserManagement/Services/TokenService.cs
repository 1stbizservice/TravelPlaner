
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
    protected string CreateAccessToken(AppUser user, IEnumerable<string> roles);
    protected RefreshToken CreateRefreshToken(AppUser user);
    public bool ValidateRefreshToken(RefreshToken? activeToken);
    public Task<IQueryable<RefreshToken>> RevokeRefreshTokens(IQueryable<RefreshToken> QTokens);
    public IQueryable<RefreshToken> GetTokensOfUserByToken(IQueryable<RefreshToken> QTokens, string token);
    public (string AccessToken, RefreshToken RefreshToken) CreateTokenPair(AppUser user, IEnumerable<string> userRoles);
}
public class TokenService(IOptions<JwtSettings> jwtSettings): ITokenService
{
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;

    public string CreateAccessToken(AppUser user, IEnumerable<string> roles)
    {
        if (user.Status != AppUserStatus.ACTIVE)
            throw new UnauthorizedAccessException().InactiveUser();
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);
        var claims = new List<Claim>()
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Name, user.DisplayName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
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
        return token;
    }
    public RefreshToken CreateRefreshToken(AppUser user)
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        var now = DateTime.UtcNow;
        return new RefreshToken()
        {
            Token = Convert.ToBase64String(bytes),
            UserId = user.Id, CreatedAt = now,
            ExpiresAt = now.AddDays(_jwtSettings.RefreshTokenDays),
        };
    }
    public (string AccessToken, RefreshToken RefreshToken) CreateTokenPair(AppUser user, IEnumerable<string> userRoles)
    {
        var AccessToken = CreateAccessToken(user, userRoles);
        var RefreshToken = CreateRefreshToken(user);
        return (AccessToken, RefreshToken);
    }

    public bool ValidateRefreshToken(RefreshToken? activeToken)
    {
        return !(activeToken is null || !activeToken.IsActive || activeToken.ReplacedBy is not null);
    }
    public async Task<IQueryable<RefreshToken>> RevokeRefreshTokens(IQueryable<RefreshToken> QTokens)
    {
        QTokens = QTokens.AsTracking();
        await QTokens.ForEachAsync(x=>x.RevokedAt = DateTime.UtcNow);
        return QTokens;
    }
    public IQueryable<RefreshToken> GetTokensOfUserByToken(IQueryable<RefreshToken> QTokens, string token)
    {
        return QTokens.Where(a => QTokens.Any(b=>a.UserId==b.UserId && b.Token == token));
    }

}