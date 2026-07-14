using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using UserManagement.DTOs.Internal;
using UserManagement.Models.App;
using UserManagement.Services.Handler;

namespace UserManagement.Services;
public class UserService(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
{
    private readonly SignInManager<AppUser> _signInManager = signInManager;
    private readonly UserManager<AppUser> _userManager = userManager;


    public async Task<AppUser> CreateUserWithPassword(RegisterPayload payload)
    {
        var signInOptions = _userManager.Options.SignIn;
        var newUser = new AppUser()
        {
            Email = payload.Email,
            DisplayName = payload.UserDisplayName,
            Status = signInOptions.RequireConfirmedEmail || signInOptions.RequireConfirmedPhoneNumber ?
                        AppUserStatus.PENDING :
                        AppUserStatus.ACTIVE
        };
        var createResult = await _userManager.CreateAsync(newUser, payload.Password);
        if (!createResult.Succeeded)
        {
            throw new EnumerableException<IdentityError>(createResult.Errors);
        }
        return newUser;
    }
}