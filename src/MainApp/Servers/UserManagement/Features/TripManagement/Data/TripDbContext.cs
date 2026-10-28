using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;
using Tp.Contracts;
using Tp.EF.AuditingConfig;
using Tp.EF.DatetimeConfig;
using Tp.GroupManagement.Interceptors;
using Tp.GroupManagement.Service;
using Tp.TripManagement.Models;

namespace Tp.TripManagement.Data;
public class TripDbContext(DbContextOptions<TripDbContext> options, ICurrentUser currentUser, IGroupScopeContext groupScopeContext) : IGroupDbContext(groupScopeContext, options)
{
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<MemberRoom> MemberRooms => Set<MemberRoom>();


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseNpgsql(options =>
        {
            options.MigrationsHistoryTable("__EFMigrationsHistory", TripModel.SCHEMA_NAME);
        });
        optionsBuilder.AddInterceptors([
            new DateTimeInterceptor(),
            new AuditingInterceptor(currentUser),
            new GroupScopeInterceptor(groupScopeContext)
        ]);
        optionsBuilder.EnableSensitiveDataLogging();

    }

    protected override void ConfigureModelOnCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(TripModel.SCHEMA_NAME);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TripModel).Assembly,  t => t.Namespace?.StartsWith("Tp.TripManagement") == true);

        modelBuilder.Entity<Tour>()
            .HasMany(tr=>tr.Trips)
            .WithOne(tp=>tp.Tour)
            .HasForeignKey(tp=>new {tp.GroupId, tp.TourId})
            .HasPrincipalKey(tr=> new {tr.GroupId, tr.Id})
             .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Tour>()
                    .HasIndex(tr=> new {tr.GroupId, tr.Id}).IsUnique();

        modelBuilder.Entity<Trip>()
            .HasMany(tp=>tp.Rooms)
            .WithOne(rm=>rm.Trip)
            .HasForeignKey(rm=>new {rm.GroupId, rm.TripId})
            .HasPrincipalKey(tp=> new {tp.GroupId, tp.Id})
             .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Trip>()
                    .HasIndex(tr=> new {tr.GroupId, tr.Id}).IsUnique();

        modelBuilder.Entity<Room>()
            .HasMany(rm=>rm.Members)
            .WithOne(mb=>mb.Room)
            .HasForeignKey(mb=>new {mb.GroupId, mb.RoomId, mb.TripId})
            .HasPrincipalKey(rm=> new {rm.GroupId, rm.Id, rm.TripId})
             .OnDelete(DeleteBehavior.Cascade);
         modelBuilder.Entity<Room>()
                    .HasIndex(tr=> new {tr.GroupId, tr.Id}).IsUnique();

         modelBuilder.Entity<MemberRoom>()

                    .HasIndex(tr=> new {tr.GroupId,tr.RoomId, tr.GroupMemberId}).IsUnique()

                    ;
    }
}