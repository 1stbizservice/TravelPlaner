using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Tp.Contracts;
using Tp.UserManagement.Data;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.Cqrs.Commands.ALogout;

public class LogoutUserHandler(UserDbContext dbContext, ICurrentUser currentUser) : IRequestHandler<LogoutUserCommand>
{
    public async Task Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        var deviceId = currentUser.DeviceId;

        await dbContext.RefreshTokens.Where(x=>x.UserId == userId && x.DeviceId == deviceId).ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.RevokedAt, DateTime.UtcNow)
                    .SetProperty(x => x.RevokedReason, RevokedReason.LOGOUT),
                    cancellationToken);
        //await dbContext.SaveChangesAsync(cancellationToken);
    }
}