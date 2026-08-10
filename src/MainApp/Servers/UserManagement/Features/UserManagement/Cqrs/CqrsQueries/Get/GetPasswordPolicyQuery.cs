using MediatR;
using Tp.UserManagement.Cqrs.DTOs;

namespace Tp.UserManagement.Cqrs.Queries.Get;
public record GetPasswordPolicyQuery : IRequest<StringPoliciesDto>;