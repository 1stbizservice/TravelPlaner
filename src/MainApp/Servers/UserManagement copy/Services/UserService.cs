using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;
using UserManagement.Data;
using UserManagement.DTOs.Internal;
using UserManagement.Models.App;
using UserManagement.Models.Base;
using UserManagement.Services.Handler;

namespace UserManagement.Services;
public class UserService(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, ITokenService tokenService, UserDbContext dbContext, ILogger<UserService> logger)
{
    private readonly SignInManager<AppUser> _signInManager = signInManager;
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly ITokenService _tokenService = tokenService;
    private readonly UserDbContext _dbContext =dbContext;
    private readonly ILogger<UserService> _logger = logger;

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
                        AppUserStatus.ACTIVE,
            Tier = UserTier.BASIC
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
            throw new EnumerableException<IdentityError>([IdentityErrorDescriber.InvalidEmail(payload.Email)]);
        var roles = await _userManager.GetRolesAsync(user);
        var (token, deviceId) = _tokenService.CreateAccessToken(user, roles);

        var refreshToken = _tokenService.CreateRefreshToken(user, deviceId, payload.Remember);
        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync();
        return new TokenResult(token, refreshToken);
    }
    public async Task<AppUser> GetUserInfo(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user!;
    }
    public async Task<bool> IsEmailExisted(string email)
    {
        return await _dbContext.Users.AnyAsync(x=>x.Email==email);
    }
    public async Task<TokenResult> RefreshLogin(string token, string deviceId)
    {
        var existing = _dbContext.RefreshTokens.FirstOrDefault(x=>x.Token == token && x.DeviceId == deviceId)
            ?? throw new UnauthorizedAccessException();
        var user = await _dbContext.Users.FirstOrDefaultAsync(x=>x.Id == existing.UserId)
                     ?? throw new UnauthorizedAccessException();
        if (!existing.IsActive) //expired or revoked
        {
            if(existing.RevokedAt != null)
            {
                var now = DateTime.UtcNow;
                user.RevokedAt = now;
                await _dbContext.RefreshTokens
                                    .Where(x=>x.UserId == existing.UserId && x.DeviceId == deviceId)
                                    .ForEachAsync(x=>x.Revoke(RevokedReason.REUSE));
                await _dbContext.SaveChangesAsync();
                _logger.LogWarning("Detect reuse token of user {UserID}", user.Id);
            }
            throw new UnauthorizedAccessException();

        }

        var userRoles = await _userManager.GetRolesAsync(user);
        var accessToken = _tokenService.CreateAccessToken(user, userRoles, deviceId);
        var refreshToken = _tokenService.CreateRefreshToken(user, deviceId, existing.IsPersistent);

        existing.Revoke(RevokedReason.ROTATE);

        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync();
        return new TokenResult(accessToken.Token, refreshToken);
    }
    public async Task Logout(string token, string deviceId)
    {
        var existing = _dbContext.RefreshTokens.FirstOrDefault(x=>x.Token == token && x.DeviceId == deviceId);
        if (existing is null) return;
        await _dbContext.RefreshTokens.Where(x=>x.UserId == existing.UserId && x.DeviceId == deviceId).ForEachAsync(x=>x.Revoke(RevokedReason.LOGOUT));
        // var tokens = _tokenService.GetTokensOfUserByToken(_dbContext.RefreshTokens, token);
        // await _tokenService.RevokeRefreshTokens(tokens);
        await _dbContext.SaveChangesAsync();
    }
    public StringPolicyResult GetPasswordPolicy()
    {
        var options = _userManager.Options.Password;
        return new StringPolicyResult(options.RequireDigit, options.RequireUppercase, options.RequireLowercase, options.RequireNonAlphanumeric, options.RequiredLength, 0, options.RequiredUniqueChars);
    }

    private async Task<AppUser?> GetUserByEmail(string email)
    {
        return await _userManager.FindByEmailAsync(email);
    }
}