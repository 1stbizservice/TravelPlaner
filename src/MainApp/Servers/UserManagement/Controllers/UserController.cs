using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserManagement.DTOs.Internal;
using UserManagement.Models.App;
using UserManagement.Services;
using UserManagement.Services.Handler;

namespace UserManagement.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UserController(UserService userService, IValidator<RegisterPayload> registerValidator) : ControllerBase
{
    private readonly UserService _userService = userService;
    private readonly IValidator<RegisterPayload> _registerValidator = registerValidator;

    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterPayload payload)
    {
        var validation = _registerValidator.Validate(payload);
        if (!validation.IsValid)
        {
            var validationResult = validation.Errors.Select(x=> new AppError(x.ErrorCode, x.ErrorMessage, x.PropertyName)).ToList();
            return new ErrorResult(validationResult).ToActionResult();
        }
        try
        {
            var createdUser = await _userService.CreateUserWithPassword(payload);
            return Ok(new {UserActivated = createdUser.Status != AppUserStatus.PENDING });
        } catch (Exception e)
        {
            if (e is EnumerableException<IdentityError> enumError)
            {
                var registerErrors = enumError.Errors;
                return new ErrorResult(registerErrors.Select(x=> new AppError(x.Code, x.Description)).ToList()).ToActionResult();
            }
            throw;
        }
    }

}