using FluentValidation;
using MediatR;

namespace Tp.UserManagement.Cqrs.Commands;

public abstract record EmailPasswordCommand<TResponse>(string Email, string Password, bool IsPersistent = false) : IRequest<TResponse>;
public class EmailPasswordCommandValidator<TResponse> : AbstractValidator<EmailPasswordCommand<TResponse>>
{
    public EmailPasswordCommandValidator()
    {
        RuleFor(x=>x.Email).NotEmpty();
        RuleFor(x=>x.Password).NotEmpty();
    }
}