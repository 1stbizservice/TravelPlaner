using Duende.IdentityServer.Models;

namespace AuthService.Config.Models;
internal class ClientConfigSettings
{
    public List<ClientConfig> Clients {get;init;} = new ();
}
internal class ClientConfig
{
    public string ClientId {get;init;} = string.Empty;
    public string ClientName {get;init;} = string.Empty;

     public List<string> AllowedGrantTypes { get; init; } = new();
    public bool RequireClientSecret { get; init; }
    public bool RequirePkce { get; init; }
    public List<string> ClientSecrets { get; set; } = new();
    public List<string> RedirectUris { get; init; } = new();
    public List<string> PostLogoutRedirectUris { get; init; } = new();
    public List<string> AllowedCorsOrigins { get; init; } = new();
    public List<string> AllowedScopes { get; init; } = new();

}    
