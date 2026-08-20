using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;

using Tp.Contracts;
using Tp.EF.AuditingConfig;
using Tp.EF.DatetimeConfig;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.Data;
public class UserDbContext(DbContextOptions<UserDbContext> options, ICurrentUser currentUser) : IdentityDbContext<AppUser, AppUserRole, int>(options)
{
    private readonly ICurrentUser _currentUser = currentUser;
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("appuser");

    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseNpgsql(options =>
        {
            options.MigrationsHistoryTable("__EFMigrationsHistory", "appuser");
        });
        optionsBuilder.AddInterceptors([
            new DateTimeInterceptor(),
            new AuditingInterceptor(_currentUser)
        ]);
        optionsBuilder.EnableSensitiveDataLogging();

    }
}