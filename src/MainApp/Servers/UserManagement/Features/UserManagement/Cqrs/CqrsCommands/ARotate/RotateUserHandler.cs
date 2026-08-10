using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tp.UserManagement.Cqrs.DTOs;
using Tp.UserManagement.Services;
using UserManagement.Data;
using UserManagement.Models.App;
using UserManagement.Services;

namespace Tp.UserManagement.Cqrs.Commands.ARotate;

public class RotateUserHander(ITokenCreationService tokenService, UserDbContext dbContext, UserManager<AppUser> userManager) : IRequestHandler<RotateUserCommand, RATokensDto>
{
    public async Task<RATokensDto> Handle(RotateUserCommand request, CancellationToken cancellationToken)
    {
        var existing = await dbContext.RefreshTokens.FirstOrDefaultAsync(x =>x.Token == request.Refresh, cancellationToken: cancellationToken)
            ?? throw new UnauthorizedAccessException();
        var user = await dbContext.Users.FirstOrDefaultAsync(x =>x.Id == existing.UserId, cancellationToken: cancellationToken)
            ?? throw new UnauthorizedAccessException();
        if (!existing.IsActive) //expired or revoked
        {
            if(existing.RevokedAt != null)
            {
                var now = DateTime.UtcNow;
                user.RevokedAt = now;
                await dbContext.RefreshTokens
                                    .Where(x=>x.UserId == existing.UserId && x.DeviceId == existing.DeviceId)
                                    .ForEachAsync(x =>x.Revoke(RevokedReason.REUSE), cancellationToken: cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            throw new UnauthorizedAccessException();
        }
        var userRoles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateAccessToken(user, userRoles.First(), existing.DeviceId);
        var refreshToken = tokenService.CreateRefreshToken(user, existing.DeviceId, existing.DeviceType, existing.IsPersistent);

        existing.Revoke(RevokedReason.ROTATE);

        dbContext.RefreshTokens.Add(refreshToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new RATokensDto(token, refreshToken.Token, refreshToken.DeviceId, refreshToken.IsPersistent ? refreshToken.ExpiresAt : null);
    }
}