using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Tp.Contracts;
using Tp.UserManagement.Data;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.Cqrs.Commands.ALogout;

public class LogoutUserHandler(UserDbContext dbContext) : IRequestHandler<LogoutUserCommand>
{
    public async Task Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        var existing = dbContext.RefreshTokens.FirstOrDefault(x=>x.Token == request.Refresh);
        if (existing is null)
        {
            Console.WriteLine("bug: no existing refresh token found");
            return;
        }
        await dbContext.RefreshTokens.Where(x=>x.UserId == existing.UserId && x.DeviceId == existing.DeviceId).ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.RevokedAt, DateTime.UtcNow)
                    .SetProperty(x => x.RevokedReason, RevokedReason.LOGOUT),
                    cancellationToken);
        //await dbContext.SaveChangesAsync(cancellationToken);
    }
}