using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;

namespace Tp.AuthenScheme.Policies;
public class  StrictUserRequirement : IAuthorizationRequirement;

public abstract class  StrictUserHandler() : AuthorizationHandler<StrictUserRequirement>
{
    protected abstract Task<bool> ValidateUser(string email, string deviceId);
    protected sealed override async Task HandleRequirementAsync(AuthorizationHandlerContext context, StrictUserRequirement requirement)
    {
        var email = context.User.FindFirstValue(JwtRegisteredClaimNames.Email);
        var deviceId = context.User.FindFirstValue(JwtRegisteredClaimNames.Sid);


        if (email is null || deviceId is null)
        {
            throw new UnauthorizedAccessException();
        }
        if (!await this.ValidateUser(email, deviceId))
        {
            throw new ForbiddenException();
        }

        context.Succeed(requirement);
    }
}

