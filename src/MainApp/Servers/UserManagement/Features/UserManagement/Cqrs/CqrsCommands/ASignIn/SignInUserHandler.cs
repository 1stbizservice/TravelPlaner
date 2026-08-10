using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.UserManagement.Cqrs.DTOs;
using Tp.UserManagement.Services;
using UserManagement.Data;
using UserManagement.Models.App;
using UserManagement.Services;

namespace Tp.UserManagement.Cqrs.Commands.ASignIn;

public class SignInUserPasswordHandler(ITokenCreationService tokenService, UserDbContext dbContext, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager) : IRequestHandler<SignInUserPasswordCommand, RATokensDto>
{
    public async Task<RATokensDto> Handle(SignInUserPasswordCommand request, CancellationToken cancellationToken)
    {
        var credentailError = new EnumerableException<IdentityError>([new IdentityError() {Code="InvalidCredential"}]);
        var user = await userManager.FindByEmailAsync(request.Email) ??  throw credentailError;
        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, true);
        if (!result.Succeeded) throw credentailError;
        /*Revoke same device type's token*/
        await dbContext.RefreshTokens
            .Where(x => x.UserId == user.Id && x.DeviceType == request.DeviceType && x.RevokedAt == null)
            .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.RevokedAt, DateTime.UtcNow)
                    .SetProperty(x => x.RevokedReason, RevokedReason.LOGOUT),
                    cancellationToken);
        var deviceId = Guid.NewGuid().ToString();
        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateAccessToken(user, roles.First(), deviceId);
        var refreshToken = tokenService.CreateRefreshToken(user, deviceId, request.DeviceType, request.IsPersistent);

        dbContext.RefreshTokens.Add(refreshToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new RATokensDto(token, refreshToken.Token, refreshToken.DeviceId, request.IsPersistent ? refreshToken.ExpiresAt : null);
    }
}