using AuthService.Data;
using AuthService.Entities;
using AuthService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AuthService.DI
{
    public static class InfrastructureDI
    {
        public static IServiceCollection AddCustomIdentity (this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AuthDbContext>(options =>
            {
               options.UseNpgsql(
                config.GetConnectionString("AuthDB"),
                npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "auth")
               );
            });

            services
            .AddIdentity<AppUser, AppRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 10;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);  

                options.SignIn.RequireConfirmedAccount = true;

                //options.Stores.ProtectPersonalData = true;
            })
            .AddEntityFrameworkStores<AuthDbContext>()
            .AddDefaultTokenProviders();
            
            return services;
        }

        //xài tạm session, nào xài duende thì bỏ
        public static IServiceCollection AddCustomSession (this IServiceCollection services, IConfiguration config)
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.InstanceName = "TravelPlaner.AuthSerivce";
                options.Configuration = config.GetSection("RedisCacheSettings:ConnectionString").Value;
            });
            return services;
        }
        
    }
}