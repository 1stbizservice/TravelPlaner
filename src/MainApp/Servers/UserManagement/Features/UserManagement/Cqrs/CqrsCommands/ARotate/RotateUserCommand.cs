using MediatR;
using Tp.UserManagement.Cqrs.DTOs;

namespace Tp.UserManagement.Cqrs.Commands.ARotate;

public record RotateUserCommand(string Refresh) : IRequest<RATokensDto>;