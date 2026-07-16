using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;

namespace UserManagement.Services.Handler;

public class ActiveUserRequirement : IAuthorizationRequirement;

public class ActiveUserHandler(IServiceScopeFactory scopeFactory) : AuthorizationHandler<ActiveUserRequirement>
{

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ActiveUserRequirement requirement)
    {
        var email = context.User.FindFirstValue(JwtRegisteredClaimNames.Email);
        if (email is null) return;
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PDbContext>();
        var status = await db.Users.Where(x=>x.Email == email).Select(x=>x.Status).FirstOrDefaultAsync();
        if (status != Models.App.AppUserStatus.ACTIVE  )
            throw new UnauthorizedAccessException().InactiveUser();
        else
            context.Succeed(requirement);
    }
};

public static class UnauthorizedAccessExceptionExtension {
    public static UnauthorizedAccessException InactiveUser(this UnauthorizedAccessException ue)
    {
        return new UnauthorizedAccessException("UserNotActive");
    }
}
