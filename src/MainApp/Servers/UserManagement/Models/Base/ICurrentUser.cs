using System.Security.Claims;

namespace UserManagement.Models.Base;
public interface ICurrentUser
{
    int Id { get; }            // 'sub' claim
    string? Email { get; }
    string? Role { get; }       // your single role claim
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
    public string? Role  => Principal?.FindFirstValue("role");
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;
}