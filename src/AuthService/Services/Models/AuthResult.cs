namespace AuthService.Serivces.Model;

internal enum AuthFalure
{
    None,
    Credentials,
    Locked,
    Validation,
    Timeout
}
internal class AuthResult
{
    public AuthFalure AuthFalure {get;} = AuthFalure.None;

    public Dictionary<string, CookieOptions> Cookies {get;init;} = new ();

    public string RedirectLocation {get; init;} = string.Empty;

    public string Message {get;init;} = string.Empty;    
 
}