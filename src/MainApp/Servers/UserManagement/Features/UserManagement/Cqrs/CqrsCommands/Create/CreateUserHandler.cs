using MediatR;
using Microsoft.AspNetCore.Identity;
using Tp.Contracts;
using Tp.UserManagement.Models.App;
using Tp.GlobalExceptionHandler;
using Tp.Policies;

namespace Tp.UserManagement.Cqrs.Commands.Create;

public class CreateUserWithPasswordCommandHandler(UserManager<AppUser> userManager) : IRequestHandler<CreateUserWithPasswordCommand, int>
{
    public async Task<int> Handle(CreateUserWithPasswordCommand request, CancellationToken cancellationToken)
    {
        var signInOptions = userManager.Options.SignIn;
        var newUser = new AppUser()
        {
            Email = request.Email,
            UserName = request.Email,
            DisplayName = request.DisplayName,
            Status = signInOptions.RequireConfirmedEmail || signInOptions.RequireConfirmedPhoneNumber ?
                        AppUserStatus.PENDING :
                        AppUserStatus.ACTIVE,
            Tier = UserTier.BASIC
        };
        var createResult = await userManager.CreateAsync(newUser, request.Password);
        if (!createResult.Succeeded)
        {
            throw new EnumerableException<IdentityError>(createResult.Errors);
        }
        createResult = await userManager.AddToRoleAsync(newUser, AppMemberRole.PRIMARY.ToString());
        if (!createResult.Succeeded)
        {
            throw new EnumerableException<IdentityError>(createResult.Errors);
        }
        return newUser.Id;
    }
}