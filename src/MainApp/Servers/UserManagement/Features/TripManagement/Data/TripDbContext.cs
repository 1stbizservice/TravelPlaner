using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;
using Tp.Contracts;
using Tp.EF.AuditingConfig;
using Tp.EF.DatetimeConfig;
using Tp.TripManagement.Models;

namespace Tp.TripManagement.Data;
public class TripDbContext(DbContextOptions<TripDbContext> options, ICurrentUser currentUser) : DbContext(options)
{
    private readonly ICurrentUser _currentUser = currentUser;
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Member> Members => Set<Member>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema(TripModel.SCHEMA_NAME);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TripModel).Assembly,  t => t.Namespace?.StartsWith("Tp.TripManagement") == true);
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseNpgsql(options =>
        {
            options.MigrationsHistoryTable("__EFMigrationsHistory", TripModel.SCHEMA_NAME);
        });
        optionsBuilder.AddInterceptors([
            new DateTimeInterceptor(),
            new AuditingInterceptor(_currentUser)
        ]);
        optionsBuilder.EnableSensitiveDataLogging();

    }
}