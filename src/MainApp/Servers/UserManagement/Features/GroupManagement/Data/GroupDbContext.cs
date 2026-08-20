using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;
using Tp.Contracts;
using Tp.EF.AuditingConfig;
using Tp.EF.DatetimeConfig;
using Tp.GroupManagement.Models.Group;

namespace GroupManagement.Data;
public class GroupDbContext(DbContextOptions<GroupDbContext> options, ICurrentUser currentUser) : DbContext(options)
{
    private readonly ICurrentUser _currentUser = currentUser;
    public DbSet<AppGroup> Groups => Set<AppGroup>();
    public DbSet<AppGroupMember> Members => Set<AppGroupMember>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("appgroup");
        modelBuilder.Entity<AppGroup>().HasMany(g=>g.Members).WithMany(m=>m.Groups).UsingEntity(j => j.ToTable("AppGroupsMembers"));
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