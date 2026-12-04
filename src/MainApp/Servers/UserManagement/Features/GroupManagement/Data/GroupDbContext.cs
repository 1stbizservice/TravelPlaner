using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;
using Tp.Contracts;
using Tp.Policies;
using Tp.EF.AuditingConfig;
using Tp.EF.DatetimeConfig;
using Tp.GroupManagement.Models.Group;
using Tp.GroupManagement.GroupScoped;
using Tp.UserManagement.Models.App;
using Tp.EF.SoftDeleteConfig;

namespace GroupManagement.Data;
public class GroupDbContext(DbContextOptions<GroupDbContext> options, ICurrentUser currentUser, IGSContext groupScopeContext) : IGSDbContext(groupScopeContext, options)
{
    private readonly ICurrentUser _currentUser = currentUser;
    public DbSet<AppGroup> Groups => Set<AppGroup>();
    public DbSet<AppGroupMember> Members => Set<AppGroupMember>();


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseNpgsql(options =>
        {
            options.MigrationsHistoryTable("__EFMigrationsHistory", "appgroup");
        });
        optionsBuilder.AddInterceptors([
            new DateTimeInterceptor(),
            new AuditingInterceptor(_currentUser)
        ]);
        optionsBuilder.EnableSensitiveDataLogging();

    }

    protected override void ConfigureModelOnCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("appgroup");
        modelBuilder.Entity<AppGroup>().Property(g=>g.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<AppGroup>().HasQueryFilter(g => g.DeletedAt != null);
        SoftDeleteConfig.ApplySoftDeleteFilter<AppGroup>(modelBuilder);
        SoftDeleteConfig.ApplySoftDeleteFilter<AppGroupMember>(modelBuilder);

        modelBuilder.Entity<AppGroupMember>().Property(g=>g.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<AppGroupMember>().Property(g=>g.GroupRole).HasDefaultValue(AppMemberRole.PARTICIPANT);

        modelBuilder.Entity<AppGroupMember>() .HasIndex(g =>new {g.UserId, g.GroupId}).HasFilter($" \"{nameof(AppGroupMember.UserId)}\" IS NOT NULL")  .IsUnique();
        modelBuilder.Entity<AppGroup>().HasMany(g=>g.Members).WithOne(m=>m.Group).HasForeignKey(m=>m.GroupId);
    }
}