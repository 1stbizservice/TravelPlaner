using MediatR;
using Tp.UserManagement.Cqrs.DTOs;

namespace Tp.UserManagement.Cqrs.Queries.Get;
public record GetUserSummaryQuery(string Email): GetUserQuery<UserSummaryDto>(Email);
public record GetUserDetailQuery(string Email) : GetUserQuery<UserDetailDto>(Email);
public abstract record GetUserQuery<TValue>(string Email) :IRequest<TValue>;
