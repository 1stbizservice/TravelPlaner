using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Tp.AuthenScheme.Policies;
public enum AuthenPolicy {STRICT, SOFT}


public static class AuthenOpt
{
    public const string STRICT = "Strict";
    public const string SOFT = "Soft";
    public const string CORS_CLIENT_DEV = "AllowClientDev";


}

public sealed class AuthSchemeBuilder
{
    private readonly IServiceCollection _services;
    private readonly AuthorizationBuilder _auth;

    internal AuthSchemeBuilder(IServiceCollection services)
    {
        _services = services;
        _auth = services.AddAuthorizationBuilder();
    }

    public AuthSchemeBuilder UseSoft(bool asDefault = false)
    {
        static void cfg(AuthorizationPolicyBuilder p) => p.RequireAuthenticatedUser();
        if (asDefault) _auth.AddDefaultPolicy(AuthenPolicy.SOFT.ToString(), cfg);
        else           _auth.AddPolicy(AuthenPolicy.SOFT.ToString(), cfg);
        return this;
    }

    public AuthSchemeBuilder UseStrict<THandler>() where THandler : StrictUserHandler
    {
        _auth.AddPolicy(AuthenPolicy.STRICT.ToString(), p =>
            p.RequireAuthenticatedUser()
             .AddRequirements(new StrictUserRequirement()));

        _services.TryAddEnumerable(
            ServiceDescriptor.Scoped<IAuthorizationHandler, THandler>());
        return this;
    }
}


