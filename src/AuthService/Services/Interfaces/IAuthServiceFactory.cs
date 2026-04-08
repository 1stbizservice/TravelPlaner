using AuthService.Serivces;

internal interface IAuthServiceFactory
{
    public IAuthService Resolve();
}