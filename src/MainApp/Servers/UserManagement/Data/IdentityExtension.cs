using Microsoft.AspNetCore.Identity;
using UserManagement.Models.App;

namespace UserManagement.Data;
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
        ).AddEntityFrameworkStores<PDbContext>()
        .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(opt =>
        {
            opt.Cookie.Name = "travelplanner.user";
            opt.Cookie.HttpOnly = true;
            opt.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            opt.Cookie.SameSite = SameSiteMode.Lax;
            opt.ExpireTimeSpan = TimeSpan.FromHours(8);
            opt.SlidingExpiration = true;
            opt.LoginPath = "/user/login";
            opt.AccessDeniedPath = "/user/access-denied";
        });

        return services;
    }
}