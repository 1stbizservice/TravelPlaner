using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Tp.Contracts;
using Tp.UserManagement.Cqrs.DTOs;
using UserManagement.Data;
using UserManagement.Models.App;

namespace Tp.UserManagement.Cqrs.Commands.Update;

public class UpdateUserDisplayNameHandler(UserManager<AppUser> userManager) : UpdateUserHandler<UpdateUserDisplayNameCommand>(userManager)
{
    protected override AppUser UpdateUser(AppUser User, UpdateUserDisplayNameCommand request)
    {
          return User.Update(request.DisplayName);
    }
}
public class UpdateUserTierHandler(UserManager<AppUser> userManager) : UpdateUserHandler<UpdateUserTierCommand>(userManager)
{
    protected override AppUser UpdateUser(AppUser User, UpdateUserTierCommand request)
    {
        return User.Update(default, request.UserTier);
    }
}
public class UpdateUserStatusHandler(UserManager<AppUser> userManager) : UpdateUserHandler<UpdateUserStatusCommand>(userManager)
{
    protected override AppUser UpdateUser(AppUser User, UpdateUserStatusCommand request)
    {
        return User.Update(default, default, request.UserStatus);
    }
}

public abstract class UpdateUserHandler<TCommand>(UserManager<AppUser> userManager) : IRequestHandler<TCommand> where TCommand : UpdateUserCommand
{
    protected abstract AppUser UpdateUser(AppUser User, TCommand request);

    public async Task Handle(TCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.Id.ToString()) ??
            throw new EnumerableException<IdentityError>([new IdentityError(){ Code = "InvalidId", Description = $"User not found by Id {request.Id}"}]);
        user = UpdateUser(user, request);
        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded) throw new EnumerableException<IdentityError>(updateResult.Errors);
    }
}





