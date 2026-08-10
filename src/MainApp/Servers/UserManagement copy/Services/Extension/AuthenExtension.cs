using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UserManagement.DTOs.Internal;
using UserManagement.Utils.Constants;

namespace UserManagement.Services.Extension;
public static class AuthenExtension
{
    public static IServiceCollection AddAuthenticationWithJwtBearer(this IServiceCollection services)
    {
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<IOptions<JwtSettings>>((bearer, jwt) =>
        {
            bearer.MapInboundClaims = false;
            var jwtSettings = jwt.Value;
            bearer.TokenValidationParameters = new TokenValidationParameters()
           {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
                ClockSkew = TimeSpan.Zero,
                NameClaimType = JwtRegisteredClaimNames.Name,
                RoleClaimType = "Role",
                ValidateTokenReplay = true
           };
           bearer.Events ??= new JwtBearerEvents();
           bearer.Events.OnMessageReceived = ctx =>
           {
               if (string.IsNullOrEmpty(ctx.Request.Headers.Authorization) &&
                ctx.Request.Cookies.TryGetValue(Cookies.ACCESS_TOKEN_KEY, out var token))
            {
                ctx.Token = token;
            }
            return Task.CompletedTask;
           };
        });
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer();


        return services;
    }
}