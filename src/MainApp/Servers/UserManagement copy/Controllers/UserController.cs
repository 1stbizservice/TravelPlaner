using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserManagement.DTOs.Internal;
using UserManagement.Models.App;
using UserManagement.Services;
using UserManagement.Services.Handler;
using UserManagement.Utils.Constants;

namespace UserManagement.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UserController(UserService userService, IValidator<RegisterPayload> registerValidator, IValidator<LoginPayload> loginPayload) : ControllerBase
{
    private readonly UserService _userService = userService;
    private readonly IValidator<RegisterPayload> _registerValidator = registerValidator;
    private readonly IValidator<LoginPayload> _loginValidator = loginPayload;
    private readonly CookieOptions accessCookieOptions = new()
        {
           HttpOnly=true,
           Secure=true,
           SameSite=SameSiteMode.Strict,
           Path=Cookies.API_PATH
        };
    private readonly CookieOptions refreshCookieOptions = new CookieOptions()
    {
        HttpOnly=true,
        Secure=true,
        SameSite=SameSiteMode.Strict,
        Path=Cookies.REFRESH_TOKEN_PATH
    };


    [HttpPost("Register")]
    public async Task<StatusCodeHttpResult> Register([FromBody] RegisterPayload payload)
    {
        var validation = _registerValidator.Validate(payload);
        if (!validation.IsValid)
        {
            throw new FluentValidation.ValidationException("", validation.Errors);
        }

        var createdUser = await _userService.CreateUserWithPassword(payload);
        return TypedResults.StatusCode(StatusCodes.Status200OK);
    }
    [HttpPost("Login")]
    public async Task<StatusCodeHttpResult> Login([FromBody] LoginPayload payload)
    {
        var validation = _loginValidator.Validate(payload);
        if (!validation.IsValid)
        {
            throw new FluentValidation.ValidationException("", validation.Errors);
        }
        await Task.Delay(2000);
        var loginResult = await _userService.SignInWithPassword(payload);
        SetRefreshTokenCookie(loginResult.RefreshToken, loginResult.DeviceId, loginResult.CookieExpiresAt);
        SetAccessTokenCookie(loginResult.AccessToken);
        return TypedResults.StatusCode(StatusCodes.Status200OK);
    }
    [HttpGet("Info")]
    [Authorize(Policy = Policies.STRICT)]
    public async Task<ActionResult<Dictionary<string,string>>> GetUserInfo([FromQuery] string? field)
    {
        var userClaim = User.Claims;
        var email = userClaim.First(x=>x.Type == JwtRegisteredClaimNames.Email).Value;
        var user = await _userService.GetUserInfo(email);
        return field switch
        {
            "status" => Ok(new { Status = user!.Status.ToString() }),
            _ => Ok(new UserInfo(user.Email ?? "", user.DisplayName)),
        };
    }


    [HttpPost("Refresh")]
    public async Task<StatusCodeHttpResult> RefreshToken()
    {
        var token = GetRefreshTokenFromCookie();
        var deviceId = GetDeviceIdFromCookie();
        var tokenResult = await _userService.RefreshLogin(token, deviceId);
        SetRefreshTokenCookie(tokenResult.RefreshToken, tokenResult.DeviceId, tokenResult.CookieExpiresAt);
        SetAccessTokenCookie(tokenResult.AccessToken);
        return TypedResults.StatusCode(StatusCodes.Status200OK);
    }
    [HttpPost("Logout")]
    [AllowAnonymous]
    public async Task<StatusCodeHttpResult> Logout()
    {
        var token = GetRefreshTokenFromCookie();
        var deviceId = GetDeviceIdFromCookie();
        try
        {
            await _userService.Logout(token,deviceId);
        } catch (Exception e)
        {

        }
        this.ClearAllCookies(DateTime.UtcNow);
        return TypedResults.StatusCode(StatusCodes.Status204NoContent);
    }
    [HttpGet("Name")]
    public async Task<ActionResult<CheckEmailResult>> CheckEmail([FromQuery] string email)
    {
        using var a = new PeriodicTimer(TimeSpan.FromSeconds(2));
        await a.WaitForNextTickAsync();
        if(await _userService.IsEmailExisted(email))
        {
            return Ok(new CheckEmailResult(true));
        }
        return Ok(new CheckEmailResult(false));
    }
    [HttpGet("Password-policy")]
    public ActionResult<StringPolicyResult> GetPasswordPolicy()
    {
        var policy = _userService.GetPasswordPolicy();
        return Ok(policy);
    }

    private void ClearAllCookies(DateTime? expiredTime)
    {
        var refreshCookieOptions = this.refreshCookieOptions;
        refreshCookieOptions.Expires = expiredTime;
        Response.Cookies.Delete(Cookies.ACCESS_TOKEN_KEY, this.accessCookieOptions);
        Response.Cookies.Delete(Cookies.REFRESH_TOKEN_KEY, refreshCookieOptions);
        Response.Cookies.Delete(Cookies.DEVICE_ID_KEY, refreshCookieOptions);
    }

    private void SetRefreshTokenCookie(string token, string deviceId, DateTime? expiredTime)
    {
        var cookieOptions = this.refreshCookieOptions;
        cookieOptions.Expires = expiredTime;
        Response.Cookies.Append(Cookies.REFRESH_TOKEN_KEY, token, cookieOptions);
        Response.Cookies.Append(Cookies.DEVICE_ID_KEY, deviceId, cookieOptions);
    }
    private void SetAccessTokenCookie(string token)
    {
        Response.Cookies.Append(Cookies.ACCESS_TOKEN_KEY, token, this.accessCookieOptions);
    }


    private string GetRefreshTokenFromCookie()
    {
        return GetStringFromCookie(Cookies.REFRESH_TOKEN_KEY);
    }
     private string GetDeviceIdFromCookie()
    {
        return GetStringFromCookie(Cookies.DEVICE_ID_KEY);
    }


    private string GetStringFromCookie(string key)
    {
         return Request.Cookies.TryGetValue(key, out var value) ? value : "";
    }
}