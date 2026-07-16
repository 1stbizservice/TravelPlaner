using FluentValidation;

namespace UserManagement.DTOs.Internal;

public record LoginPayload(string Email, string Password);
public class LoginPayloadValidator : AbstractValidator<LoginPayload>
{
    public LoginPayloadValidator()
    {
        RuleFor(x=>x.Email).NotEmpty();
        RuleFor(x=>x.Password).NotEmpty();
    }

}