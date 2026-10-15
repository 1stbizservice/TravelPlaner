using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;


namespace Tp.Cqrs.Common.Behaviors;

public static class BehaviorsRegister
{
        public static IServiceCollection AddCqrsCommonBehaviors(this IServiceCollection services, params Assembly[] handlerAssemblies)
        {
            Console.WriteLine("registering cqrs");
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(handlerAssemblies);
            });
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(FluentValidateRequestBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LogRequestBehavior<,>));
            services.AddValidatorsFromAssemblies(handlerAssemblies);


            return services;
        }
}