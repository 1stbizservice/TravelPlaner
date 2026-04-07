using Duende.IdentityServer.Models;

namespace AuthService.Config;

internal static class IdentityServerConfig
{
    

    public static IServiceCollection AddIdentityServerConfig(this IServiceCollection services, IConfiguration configuration)
    {
        
        services.AddIdentityServer(options =>
        {
            options.Events.RaiseErrorEvents = true;
            options.Events.RaiseInformationEvents = true;
            options.Events.RaiseFailureEvents = true;
            options.Events.RaiseSuccessEvents = true;
        })
        .AddInMemoryIdentityResources(DuendeConfig.IdentityResources)
        .AddInMemoryApiScopes(DuendeConfig.ApiScopes)
        .AddInMemoryClients(DuendeConfig.IdentityClients(configuration));
       

        return services;
        
    }    
}