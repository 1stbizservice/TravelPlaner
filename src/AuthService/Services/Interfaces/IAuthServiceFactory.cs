using AuthService.Serivces;

public interface IAuthServiceFactory
{
    public IAuthService Resolve();
}