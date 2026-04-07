using AuthService.Config.Models;
using Duende.IdentityServer.Models;

namespace AuthService.Config;
 

internal static class ClientConfigLoader
{
    public static IEnumerable<Client> LoadClientsFromSetting(IConfiguration configuration)
    {
        var setting = configuration
        .GetSection("IdentityService")
        .Get<ClientConfigSettings>();

        if (setting?.Clients == null || setting.Clients.Count == 0)
        {
            throw new InvalidOperationException("No Identity clients in appsetting");
        }
        var ClientGrantTypes = new ClientGrantTypes();
        foreach(var client in setting.Clients)
        {
            Client apiClient = new Client()
            {
                ClientId = client.ClientId,
                ClientName = client.ClientName,
                AllowedGrantTypes = ClientGrantTypes.ExpandUniqueGrantTypes(client.AllowedGrantTypes),
                RequireClientSecret = client.RequireClientSecret,
                RequirePkce = client.RequirePkce,
                RedirectUris = client.RedirectUris,
                PostLogoutRedirectUris = client.PostLogoutRedirectUris,
                AllowedCorsOrigins = client.AllowedCorsOrigins,
                AllowedScopes = client.AllowedScopes,
                AllowOfflineAccess = true,
                AccessTokenLifetime = 12400,
                RefreshTokenUsage = TokenUsage.OneTimeOnly,
                RefreshTokenExpiration = TokenExpiration.Sliding,
                SlidingRefreshTokenLifetime = 604800, 
            };

            if (client.ClientSecrets.Any())
            {
                apiClient.ClientSecrets = client.ClientSecrets.Select(s => new Secret(s.Sha256())).ToList();
            }
            yield return apiClient;
        }
    }



    
        
    
}