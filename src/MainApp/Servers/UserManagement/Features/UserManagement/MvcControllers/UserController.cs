using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Tp.AuthenScheme;
using Tp.AuthenScheme.Policies;
using Tp.Contracts;
using Tp.UserManagement.Cqrs.Commands.ALogout;
using Tp.UserManagement.Cqrs.Commands.ARotate;
using Tp.UserManagement.Cqrs.Commands.ASignIn;
using Tp.UserManagement.Cqrs.Commands.Create;
using Tp.UserManagement.Cqrs.DTOs;
using Tp.UserManagement.Cqrs.Queries.Check;
using Tp.UserManagement.Cqrs.Queries.Get;
using Tp.UserManagement.Services;


namespace Tp.UserManagement.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UserController(ISender sender, AuthCookieService cookieService, ICurrentUser currentUser) : ControllerBase
{
    private readonly ISender _sender = sender;
    private readonly AuthCookieService _cookies = cookieService;
    private readonly ICurrentUser _currentUser = currentUser;


    [HttpPost("Register")]
    public async Task<StatusCodeHttpResult> Register([FromBody] CreateUserWithPasswordCommand command,  CancellationToken ct)
    {
        await _sender.Send(command, ct);
        return TypedResults.StatusCode(StatusCodes.Status200OK);
    }
    [HttpPost("Login")]
    public async Task<StatusCodeHttpResult> Login([FromBody] SignInUserPasswordCommand command, CancellationToken ct)
    {

        var raTokens = await _sender.Send(command, ct);
        _cookies.SetTokenPair(raTokens.Access, raTokens.Refresh, raTokens.DeviceId, raTokens.PersistentTime);
        return TypedResults.StatusCode(StatusCodes.Status200OK);
    }
    [HttpGet("Info")]
    [Authorize(Policy = Policies.STRICT)]
    public async Task<ActionResult<UserSummaryDto>> GetUserInfo( CancellationToken ct)
    {
        return await _sender.Send(new GetUserSummaryQuery(_currentUser.Email!), ct);
    }
    [HttpGet("Detail")]
    [Authorize]
    public async Task<ActionResult<UserDetailDto>> GetUserDetail( CancellationToken ct)
    {
        return await _sender.Send(new GetUserDetailQuery(_currentUser.Email!), ct);
    }

    [HttpPost("Refresh")]
    public async Task<StatusCodeHttpResult> RefreshToken(CancellationToken ct)
    {
        var token = _cookies.GetRefreshTokenFromCookie();
        try
        {
                var raTokens = await _sender.Send(new RotateUserCommand(token), ct);
            _cookies.SetTokenPair(raTokens.Access, raTokens.Refresh, raTokens.DeviceId, raTokens.PersistentTime);
            return TypedResults.StatusCode(StatusCodes.Status200OK);
        } catch(UnauthorizedAccessException exp)
        {
            _cookies.ClearAllCookies(DateTime.UtcNow);
            return TypedResults.StatusCode(StatusCodes.Status401Unauthorized);
        }

    }
    [HttpPost("Logout")]
    [AllowAnonymous]
    public async Task<StatusCodeHttpResult> Logout(CancellationToken ct)
    {
        var token = _cookies.GetRefreshTokenFromCookie();
        try
        {
            await _sender.Send(new LogoutUserCommand(token), ct);
        } catch (Exception) {};
        _cookies.ClearAllCookies(DateTime.UtcNow);
        return TypedResults.StatusCode(StatusCodes.Status204NoContent);
    }
    [HttpGet("Name")]
    public async Task<StatusCodeHttpResult> CheckEmail([FromQuery] string email, CancellationToken ct)
    {
        Console.WriteLine("hit");
        if (!await _sender.Send(new CheckUserEmailQuery(email), ct)) return TypedResults.StatusCode(StatusCodes.Status204NoContent);
        return  TypedResults.StatusCode(StatusCodes.Status409Conflict);
    }
    [HttpGet("Password-policy")]
    public async Task<ActionResult<StringPoliciesDto>> GetPasswordPolicy(CancellationToken ct)
    {
        var policy = await _sender.Send(new GetPasswordPolicyQuery(), ct);
        return Ok(policy);
    }

}