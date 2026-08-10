using System.Reflection;
using Tp.UserManagement.Cqrs.Behaviors;

namespace Tp.UserManagement.DI;
public static class CqrsExtension
{
    public static IServiceCollection AddCqrsServices(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddOpenBehaviors([
                typeof(LogRequestBehavior<,>),
                typeof(FluentValidateRequestBehavior<,>)
            ]);
        });
        return services;
    }
}