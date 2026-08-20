using FluentValidation;
using MediatR;
using Tp.UserManagement.Cqrs.DTOs;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.Cqrs.Commands.ASignIn;

public record SignInUserPasswordCommand(DeviceType DeviceType, string Email, string Password, bool IsPersistent = false) : EmailPasswordCommand<RATokensDto>(Email, Password);

//SignInUserGoogleCommand
public class SignInUserPasswordCommandValidator : AbstractValidator<SignInUserPasswordCommand>
{
    public SignInUserPasswordCommandValidator()
    {
        RuleFor(x=>x.DeviceType).IsInEnum();
    }
}
