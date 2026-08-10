using System.Security.Claims;

namespace UserManagement.Models.Base;
public enum UserTier {BASIC, PRO, ULTRA}
public interface ICurrentUser
{
    int Id { get; }
    string? Email { get; }
    UserTier Tier {get;}
    bool IsAuthenticated { get; }
}

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public int Id =>
        int.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? Principal?.FindFirstValue("sub"), out var id)
            ? id
            : 0; // or throw for endpoints that require auth

    public string? Email => Principal?.FindFirstValue("email");
    public UserTier Tier => Enum.TryParse<UserTier>(Principal?.FindFirstValue("tier"),out UserTier  tier) ? tier : UserTier.BASIC;
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;
}