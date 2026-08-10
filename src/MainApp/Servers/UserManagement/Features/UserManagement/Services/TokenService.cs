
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
using Tp.AuthenScheme;
using Tp.AuthenScheme.Services;
using UserManagement.Data;
using UserManagement.Models.App;
using UserManagement.Services.Handler;

namespace Tp.UserManagement.Services;
public interface ITokenCreationService
{
    public string CreateAccessToken(AppUser user, string role, string deviceId);
    public RefreshToken CreateRefreshToken(AppUser user, string deviceId, DeviceType deviceType, bool isPersistent);

}
public class TokenCreationService(JwtTokenService jwtService): ITokenCreationService
{
    public string CreateAccessToken(AppUser user, string role, string deviceId)
    {
        var descriptor = jwtService.GetTokenDescriptor(user.Id.ToString(),user.Email!, user.DisplayName, role, deviceId,
             new Dictionary<string, string>{
                ["Status"] = user.Status.ToString(),
                ["Tier"] = user.Tier.ToString()
            });
        var handler = new JsonWebTokenHandler();
        var token = handler.CreateToken(descriptor );
        return token;
    }
    public RefreshToken CreateRefreshToken(AppUser user, string deviceId,  DeviceType deviceType, bool isPersistent)
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return new RefreshToken()
        {
            Token = Convert.ToBase64String(bytes),
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt =  jwtService.RefreshExpireDay(isPersistent),
            DeviceId = deviceId,
            DeviceType = deviceType,
            IsPersistent = isPersistent,
        };
    }



}