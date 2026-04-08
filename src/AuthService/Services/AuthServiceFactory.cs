namespace AuthService.Serivces;
internal class AuthServiceFactory : IAuthServiceFactory
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IServiceProvider _sp;

    public AuthServiceFactory(IHttpContextAccessor httpContextAccessor, IServiceProvider sp)
    {
        _httpContextAccessor = httpContextAccessor;
        _sp =sp;
    }

    public IAuthService Resolve()
    {
        return _sp.GetRequiredService<AuthSessionService>();
    }


}