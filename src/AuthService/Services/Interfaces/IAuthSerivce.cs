using AuthService.Model;
using AuthService.Serivces.Model;

namespace AuthService.Serivces;
internal interface IAuthService
{
    string ProviderName {get;} 

    public Task<AuthResult> Login(LoginRequest req);
    public Task<AuthResult> Register(RegisterRequest req);
    public Task<AuthResult> RefreshToken(TokenRequest req);
    public Task<AuthResult> Logout(TokenRequest req);
    public Task<UserInfo> GetUser(Guid userId);

}