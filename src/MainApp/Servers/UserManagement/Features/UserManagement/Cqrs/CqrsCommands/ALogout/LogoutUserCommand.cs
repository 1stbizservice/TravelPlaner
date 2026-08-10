using MediatR;

namespace Tp.UserManagement.Cqrs.Commands.ALogout;
public record LogoutUserCommand(string Refresh) : IRequest;