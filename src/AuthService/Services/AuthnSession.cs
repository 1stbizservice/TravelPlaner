using AuthService.Entities;
using AuthService.Model;
using AuthService.Serivces.Model;
using Microsoft.AspNetCore.Identity;
using Serilog;

namespace AuthService.Serivces;

internal class AuthSessionService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;

    public string ProviderName => "AuthnSession";

    public AuthSessionService(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserInfo> GetUser(Guid userId) 
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user != null)
        {
            return new UserInfo(user.UserName ?? "", user.Email ?? "", user.AvatarUrl ?? "", user.Plans != null ? user.Plans.Name :"");   
        }
        throw new Exception();
    }

    public Task<AuthResult> Login(LoginRequest req)
    {
        throw new NotImplementedException();
    }

    public Task<AuthResult> Logout(TokenRequest req)
    {
        throw new NotImplementedException();
    }

    public Task<AuthResult> RefreshToken(TokenRequest req)
    {
        throw new NotImplementedException();
    }

    public async Task<AuthResult> Register(RegisterRequest req)
    {
        var user = new AppUser();
        user.UserName = req.Username;
        user.Email = req.Email;
        
        
      

        if (await _userManager.FindByEmailAsync(req.Email) != null)
        {
            return new AuthResult()
            {
                AuthFalure = AuthFalure.UserCreated,
            };
        }
        
        var identity = await _userManager.CreateAsync(user, req.Password);
        if (identity.Succeeded == false)
        {
            var error = string.Join<string>(",", identity.Errors.Select(x => $"code:{x.Code}-msg: {x.Description}"));
            Log.Error(error);
            return new AuthResult()
            {
                AuthFalure = AuthFalure.Credentials,
                Message = error
            };

        }
      
            
            return new AuthResult()
            {
                AuthFalure = AuthFalure.None,
                Cookies = new Dictionary<string, CookieOptions>() {["TravelPlaner"] =  new CookieOptions()}

            };
            
            
        
        
    }
}