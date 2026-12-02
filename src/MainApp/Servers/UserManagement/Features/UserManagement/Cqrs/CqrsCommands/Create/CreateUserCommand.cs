using FluentValidation;
using MediatR;
using Tp.Contracts;
using Tp.UserManagement.Cqrs.DTOs;

namespace Tp.UserManagement.Cqrs.Commands.Create;

public record CreateUserWithPasswordCommand(string DisplayName, string Email, string Password): EmailPasswordCommand<int>(Email, Password);



