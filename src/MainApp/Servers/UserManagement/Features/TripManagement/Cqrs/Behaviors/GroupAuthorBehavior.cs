using MediatR;
using Tp.Contracts;
using Tp.Contracts.Group;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.Request;
using Tp.GroupManagement.Service;
using Tp.TripManagement.Data;
using Tp.TripManagement.Models;

namespace Tp.TripManagement.Cqrs.Behaviors;

public sealed class GroupAuthorBehavior<TRequest, TResponse>(IRequestGroupContext requestGroup, ICurrentUser currentUser, IGroupQueryProvider groupProvider, IGroupScopeContext groupScope) : IPipelineBehavior<TRequest, TResponse> where TRequest : IGroupScopeRequest
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {

        Guid groupId = requestGroup.GroupId ?? throw new InvalidOperationException("GroupId is not set when query");
        var currentGroup = (await groupProvider.GetGroupMembers(groupId, currentUser.Id, cancellationToken)).FirstOrDefault() ?? throw new NotFoundException("groupId is invalid");
        groupScope.Set(currentGroup.GroupId, currentGroup.MemberId);
        return await next(cancellationToken);
    }
}

