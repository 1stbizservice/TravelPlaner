using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UserManagement.Data;
using UserManagement.DTOs.Internal;
using UserManagement.Models.App;
using UserManagement.Services.Handler;

namespace UserManagement.Services;
public class UserService(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, ITokenService tokenService, PDbContext dbContext)
{
    private readonly SignInManager<AppUser> _signInManager = signInManager;
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly ITokenService _tokenService = tokenService;
    private readonly PDbContext _dbContext =dbContext;


    public async Task<AppUser> CreateUserWithPassword(RegisterPayload payload)
    {
        var signInOptions = _userManager.Options.SignIn;
        var newUser = new AppUser()
        {
            Email = payload.Email,
            UserName = payload.Email,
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
        createResult = await _userManager.AddToRoleAsync(newUser, AppRoles.PRIMARY.ToString());
        if (!createResult.Succeeded)
        {
            throw new EnumerableException<IdentityError>(createResult.Errors);
        }
        return newUser;
    }
    public async Task<TokenResult> SignInWithPassword(LoginPayload payload)
    {
        var IdentityErrorDescriber = new IdentityErrorDescriber();
        var user = await _userManager.FindByEmailAsync(payload.Email);
        if (user is null)
            throw new EnumerableException<IdentityError>([IdentityErrorDescriber.InvalidEmail(payload.Email)]);
        var result = await _signInManager.CheckPasswordSignInAsync(user, payload.Password, true);
        if (!result.Succeeded)
            throw new UnauthorizedAccessException();
        var roles = await _userManager.GetRolesAsync(user);
        var (token, refreshToken)  = _tokenService.CreateTokenPair(user, roles);
        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync();
        return new TokenResult(token, refreshToken.Token);
    }
    public async Task<UserInfo> GetUserInfo(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return new UserInfo(user!.Email!, user.DisplayName);
    }
    public async Task<TokenResult> RefreshLogin(string token)
    {
        var tokens = _tokenService.GetTokensOfUserByToken(_dbContext.RefreshTokens, token);
        var currentRefreshToken = await tokens.FirstOrDefaultAsync();
        if (!_tokenService.ValidateRefreshToken(currentRefreshToken))
        {
            tokens = await _tokenService.RevokeRefreshTokens(tokens);
            await _dbContext.SaveChangesAsync();
            throw new UnauthorizedAccessException();
        }
        var user = await _dbContext.Users.FirstOrDefaultAsync(x=>x.Id == currentRefreshToken!.UserId)
                     ?? throw new UnauthorizedAccessException();
        var userRoles = await _userManager.GetRolesAsync(user);
        var (accessToken, refreshToken)  = _tokenService.CreateTokenPair(user, userRoles);
        currentRefreshToken!.ReplacedBy = refreshToken.Token;
        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync();
        return new TokenResult(accessToken, refreshToken.Token);
    }
    public async Task Logout(string token)
    {
        var tokens = _tokenService.GetTokensOfUserByToken(_dbContext.RefreshTokens, token);
        await _tokenService.RevokeRefreshTokens(tokens);
        await _dbContext.SaveChangesAsync();
    }

}