using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using AuthService.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Options;

namespace AuthService.Data
{
    internal class AuthDbContext : IdentityDbContext<AppUser, AppRole, Guid> 
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) {}

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.HasDefaultSchema("auth");

            builder.ApplyConfigurationsFromAssembly(typeof(AuthDbContext).Assembly); 
        }   

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
                configurationBuilder.Properties<DateTime>().HaveConversion<DateTimeToUTCConverter>();
        
        }

        public class DateTimeToUTCConverter : ValueConverter<DateTime, DateTime>
        {
            public DateTimeToUTCConverter() : base(v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(), v =>v){}
        }

    }

    

}