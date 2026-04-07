
using Duende.IdentityServer.Models;

namespace AuthService.Config.Models;

internal sealed class ClientGrantTypes
 {
    public ICollection<string> AuthorizationCode { get; } = GrantTypes.Code;
    public ICollection<string> ClientCredentials { get; } = GrantTypes.ClientCredentials;
    public ICollection<string> RefreshToken { get; } = new[] { "refresh_token" };
    public IReadOnlyDictionary<string, ICollection<string>> Categories { get; }

  public ClientGrantTypes()
  {
    Categories = new Dictionary<string, ICollection<string>>
    {
      ["authorization_code"] = AuthorizationCode,
      ["client_credentials"] = ClientCredentials,
      ["refresh_token"] = RefreshToken
    };
  }

  public HashSet<string> ExpandUniqueGrantTypes(IEnumerable<string> grantTypesConfig)
  {
    var result = new HashSet<string>( StringComparer.OrdinalIgnoreCase);
    foreach(var grant in grantTypesConfig)
    {
      if (Categories.TryGetValue(grant, out ICollection<string>? officialGrantList))
      {
        foreach(var officialGrant in officialGrantList)
        {

          result.Add(officialGrant);
        }
      }
      else
      {
          result.Add(grant);
      }
    }
    return result;
  }


}
