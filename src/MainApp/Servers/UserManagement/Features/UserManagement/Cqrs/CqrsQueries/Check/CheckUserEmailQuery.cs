using MediatR;

namespace Tp.UserManagement.Cqrs.Queries.Check;
public record CheckUserEmailQuery(string Email) : IRequest<bool>;