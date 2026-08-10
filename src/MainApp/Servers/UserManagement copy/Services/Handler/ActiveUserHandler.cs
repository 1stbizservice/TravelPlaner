using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;

namespace UserManagement.Services.Handler;

public class  StrictUserRequirement : IAuthorizationRequirement;

public class StrictUserHandler(IServiceScopeFactory scopeFactory) : AuthorizationHandler<StrictUserRequirement>
{

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, StrictUserRequirement requirement)
    {
        var email = context.User.FindFirstValue(JwtRegisteredClaimNames.Email);
        var deviceId = context.User.FindFirstValue(JwtRegisteredClaimNames.Sid);
        if (email is null) return;
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();

        if (!await db.RefreshTokens.AnyAsync(x=> x.User.Email == email
                                                && x.User.Status == Models.App.AppUserStatus.ACTIVE
                                                && x.DeviceId == deviceId
                                                && x.RevokedAt == null))
        {
            throw new UnauthorizedAccessException();
        }
        context.Succeed(requirement);
    }
};

public static class UnauthorizedAccessExceptionExtension {
    public static UnauthorizedAccessException InactiveUser(this UnauthorizedAccessException ue)
    {
        return new UnauthorizedAccessException("UserNotActive");
    }

}
