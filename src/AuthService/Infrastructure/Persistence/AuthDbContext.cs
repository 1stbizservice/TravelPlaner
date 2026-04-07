using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AuthService.Infrastructure.Persistence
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
    }

}