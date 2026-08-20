using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tp.EF.AuditingConfig;

namespace Tp.TripManagement.Models;
public enum TourStatus
{
    Planning = 1,
    OnGoing  = 2,
    Archived = 3
}

public class Tour : IAuditable
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid OwnerId { get; private set; }          // soft ref, no FK
    public string Name { get; private set; } = null!;
    public TourStatus Status { get; private set; } = TourStatus.Planning;
    private readonly List<Trip> _trips = [];
    public IReadOnlyCollection<Trip> Trips => _trips;

    private readonly List<Member> _members = [];
    public IReadOnlyCollection<Member> Members => _members;

    public DateTime CreatedAt { get;set; }
    public int CreatedBy { get;set; }
    public DateTime ModifiedAt  { get;set; }
    public int ModifiedBy  { get;set; }
}

public class TourConfiguration : IEntityTypeConfiguration<Tour>
{
    public void Configure(EntityTypeBuilder<Tour> b)
    {
        b.ToTable("Tours", TripModel.SCHEMA_NAME);
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.OwnerId).IsRequired();
        b.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        b.HasIndex(x => new { x.OwnerId, x.Status });

        b.ToTable(t => t.HasCheckConstraint(
            "CK_Tours_Status",
            """ "Status" IN ('Planning','OnGoing','Archived') """));
    }
}