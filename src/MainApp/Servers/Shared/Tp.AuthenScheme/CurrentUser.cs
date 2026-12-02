using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Tp.Contracts;
using System.IdentityModel.Tokens.Jwt;
using Tp.Policies;

namespace Tp.AuthenScheme;
public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public int Id =>
        int.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? Principal?.FindFirstValue("sub"), out var id)
            ? id
            : 0; // or throw for endpoints that require auth

    public string? Email => Principal?.FindFirstValue(JwtRegisteredClaimNames.Email);
    public UserTier Tier => Enum.TryParse<UserTier>(Principal?.FindFirstValue("Tier"),out UserTier  tier) ? tier : UserTier.BASIC;
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    public string? DeviceId => Principal?.FindFirstValue(JwtRegisteredClaimNames.Sid);

    public string? Name => Principal?.Identity?.Name;



}