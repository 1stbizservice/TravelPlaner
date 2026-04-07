using Duende.IdentityServer.Models;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Config;

public static class DuendeConfig
{

    public  static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[] {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResources.Email(),
        };

    public static IEnumerable<ApiScope> ApiScopes => 
        new ApiScope[]
        {
          new ApiScope("travelplaner.read"),
          new ApiScope("travelplaner.write"),
          new ApiScope("travelplaner.admin")
        };   
         
    public static IEnumerable<Client> IdentityClients(IConfiguration configuration) => ClientConfigLoader.LoadClientsFromSetting(configuration);


}