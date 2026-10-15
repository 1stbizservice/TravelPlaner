using Microsoft.AspNetCore.Http;
using Tp.GroupManagement.Service;

namespace Tp.GroupManagement.Service;


[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
public class GroupScopedAttribute : Attribute;
public sealed class GroupScopedMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IRequestGroupContext groupScope)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<GroupScopedAttribute>() is not null )
        {
            context.Request.RouteValues.TryGetValue("GroupId", out var routeValue);
            Console.WriteLine($"Debug2 {routeValue} at {endpoint}");
            if (routeValue is null ||
                !Guid.TryParse(routeValue?.ToString(), out var groupId ) ||
                groupId == Guid.Empty)
            {

                throw new InvalidOperationException("Cannot parse groupId of route value");
            }
            groupScope.Set(groupId);


        }
        await next(context);
    }
}