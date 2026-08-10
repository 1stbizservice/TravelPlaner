using MediatR;
using Tp.Contracts;
using Tp.UserManagement.Cqrs.DTOs;

namespace Tp.UserManagement.Cqrs.Commands.Update;
public record UpdateUserDisplayNameCommand(int Id, string DisplayName) : UpdateUserCommand(Id);
public record UpdateUserTierCommand(int Id, UserTier UserTier) : UpdateUserCommand(Id);
public record UpdateUserStatusCommand(int Id, AppUserStatus UserStatus) : UpdateUserCommand(Id);
public abstract record UpdateUserCommand(int Id) :IRequest;