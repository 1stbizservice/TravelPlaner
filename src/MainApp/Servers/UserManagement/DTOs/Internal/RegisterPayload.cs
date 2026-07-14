using FluentValidation;

namespace UserManagement.DTOs.Internal;

public record RegisterPayload(string Email, string UserDisplayName, string Password);
public class RegisterPayloadValidator : AbstractValidator<RegisterPayload>
{
    public RegisterPayloadValidator()
    {
        RuleFor(x=>x.Email).NotEmpty();
        RuleFor(x=>x.Password).NotEmpty();
    }

}