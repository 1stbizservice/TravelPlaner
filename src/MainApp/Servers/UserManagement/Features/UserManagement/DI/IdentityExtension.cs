using Microsoft.AspNetCore.Identity;
using Tp.UserManagement.Data;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.DI;
public static class IdentityExtentions
{
    public static IServiceCollection AddIdentityConfigs(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentity<AppUser, AppUserRole>(opt =>
            {
                // Password
                opt.Password.RequiredLength = 8;
                opt.Password.RequireDigit = true;
                opt.Password.RequireUppercase = true;
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequiredUniqueChars = 2;

                // Lockout
                opt.Lockout.MaxFailedAccessAttempts = 5;
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                opt.Lockout.AllowedForNewUsers = true;

                // User
                opt.User.RequireUniqueEmail = true;


                // SignIn — your activation rule
                opt.SignIn.RequireConfirmedEmail = false;
                opt.SignIn.RequireConfirmedAccount = false;
                opt.SignIn.RequireConfirmedPhoneNumber = false;

                opt.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider;


            }
        ).AddEntityFrameworkStores<UserDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }
}