using Microsoft.AspNetCore.Http;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.GroupScoped;
using Tp.Policies;

namespace Tp.GroupManagement.GroupScoped;


[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
public class GroupScopedAttribute : Attribute;
public sealed class GSMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IGSContext groupScope, ICurrentUser currentUser, IGSQueryProvider groupProvider)
    {
        var cancellationToken = context.RequestAborted;
        var endpoint = context.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<GroupScopedAttribute>() is not null )
        {
            context.Request.RouteValues.TryGetValue("GroupId", out var routeValue);
            Console.WriteLine($"Debug group scoped {routeValue} at {endpoint.DisplayName}");
            if (routeValue is null ||
                !Guid.TryParse(routeValue?.ToString(), out var groupId ) ||
                groupId == Guid.Empty)
            {

                throw new ForbiddenException();
            }
            var currentGroup = (await groupProvider.GetGroupMembers(groupId, currentUser.Id, cancellationToken)).FirstOrDefault()
                ?? throw new NotFoundException("groupId is invalid");

            var actorRole = currentGroup.IsOwner ? GroupActorRole.Owner : (currentGroup.GroupRole == AppMemberRole.PRIMARY ? GroupActorRole.Primary : GroupActorRole.Participant);
            groupScope.Set(groupId, currentGroup.MemberId, currentGroup.UserId , actorRole);


        }
        await next(context);
    }
}