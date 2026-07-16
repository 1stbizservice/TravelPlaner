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

namespace UserManagement.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UserController(UserService userService, IValidator<RegisterPayload> registerValidator, IValidator<LoginPayload> loginPayload) : ControllerBase
{
    private readonly UserService _userService = userService;
    private readonly IValidator<RegisterPayload> _registerValidator = registerValidator;
    private readonly IValidator<LoginPayload> _loginValidator = loginPayload;


    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterPayload payload)
    {
        var validation = _registerValidator.Validate(payload);
        if (!validation.IsValid)
        {
            throw new FluentValidation.ValidationException("", validation.Errors);
        }

        var createdUser = await _userService.CreateUserWithPassword(payload);
        return Ok(new {UserActivated = createdUser.Status != AppUserStatus.PENDING });
    }
    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginPayload payload)
    {
        var validation = _loginValidator.Validate(payload);
        if (!validation.IsValid)
        {
            throw new FluentValidation.ValidationException("", validation.Errors);
        }
        var (token, refreshToken) = await _userService.SignInWithPassword(payload);
        return Ok(new TokenResult(token, refreshToken));
    }
    [HttpGet("Info")]
    [Authorize]
    public async Task<IActionResult> GetUserInfo()
    {
        var userClaim = User.Claims;
        var email = userClaim.First(x=>x.Type == JwtRegisteredClaimNames.Email).Value;
        var user = await _userService.GetUserInfo(email);
        return Ok(user);
    }
    [HttpPost("Refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenPayload payload)
    {
        return Ok(await _userService.RefreshLogin(payload.token));
    }
    [HttpPost("Logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenPayload payload)
    {
        await _userService.Logout(payload.token);
        return Ok();
    }
}