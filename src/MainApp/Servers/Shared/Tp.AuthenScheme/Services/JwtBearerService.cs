using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Tp.AuthenScheme.Services;

public sealed class ConfigureJwtBearer(JwtTokenService jwtService) : IConfigureNamedOptions<JwtBearerOptions>
{
    public void Configure(string? name, JwtBearerOptions options)
    {
        if (name != JwtBearerDefaults.AuthenticationScheme) return;
        options.TokenValidationParameters = jwtService.GetTokenValidation();
        options.MapInboundClaims = false;
        options.Events ??= new JwtBearerEvents();
        options.Events.OnMessageReceived = ctx =>
        {
            if (!ctx.Request.Headers.ContainsKey(Microsoft.Net.Http.Headers.HeaderNames.Authorization))
            {
                var provider = ctx.HttpContext.RequestServices.GetRequiredService<IAccessTokenProvider>();
                ctx.Token ??= provider.Resolve(ctx.HttpContext);
            }
            return Task.CompletedTask;
        };
    }

    public void Configure(JwtBearerOptions options)
    {
        Configure(Options.DefaultName, options);
    }
}

public interface IAccessTokenProvider
{
    string? Resolve(HttpContext context);
}