
using System.Security.Claims;
using System.Text;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Tp.AuthenScheme.Policies;
using Tp.AuthenScheme.Services;
using Tp.Contracts;

namespace Tp.AuthenScheme;

public static class AuthenSchemeWithJwt
{
    public static IServiceCollection AddAuthenSchemeWithJwt<ITokenProvider>(this IServiceCollection services, Action<AuthSchemeBuilder> configure )
        where ITokenProvider : class, IAccessTokenProvider
    {
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddOptions<JwtSettings>().BindConfiguration("JwtSettings").ValidateOnStart();
        services.AddSingleton<JwtTokenService>();

        services.AddScoped<IAccessTokenProvider, ITokenProvider>();
        services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfigureJwtBearer>();

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer();

        configure(new AuthSchemeBuilder(services));

        return services;
    }
}
