namespace AuthService.Serivces.Model;

public enum AuthFalure
{
    None,
    UserCreated,
    Credentials,
    Locked,
    Validation,
    Timeout
}
public class AuthResult
{
    public AuthFalure AuthFalure {get;init;} = AuthFalure.None;

    public Dictionary<string, CookieOptions> Cookies {get;init;} = new ();

    public string RedirectLocation {get; init;} = string.Empty;

    public string Message {get;init;} = string.Empty;    
 
}