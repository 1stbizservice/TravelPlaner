using Tp.EF.AuditingConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tp.GroupManagement.GroupScoped;
namespace Tp.TripManagement.Models;
public class Trip(string location, DateOnly dateFrom, DateOnly dateTo, Guid tourId) : IAuditable, IGSEntity
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid TourId { get; private set; } = tourId;
    public string Location { get; private set; } = location;
    public DateOnly DateFrom { get; private set; } = dateFrom;
    public DateOnly DateTo { get; private set; } = dateTo;

    public Tour Tour { get; private set; } = null!;

    private readonly List<Room> _rooms = [];
    public IReadOnlyCollection<Room> Rooms => _rooms;

    private readonly List<MemberRoom> _allocations = [];
    public IReadOnlyCollection<MemberRoom> Allocations => _allocations;

    public DateTime CreatedAt { get;set; }
    public int CreatedBy { get;set; }
    public DateTime ModifiedAt  { get;set; }
    public int ModifiedBy  { get;set; }

    public Guid GroupId {get; private set;}
     public DateTime? DeletedAt { get; set ; } = null;
    public Guid? DeletionId { get; set; } = null;
}

public class TripConfiguration : IEntityTypeConfiguration<Trip>
{
    public void Configure(EntityTypeBuilder<Trip> b)
    {
        b.ToTable("Trips", TripModel.SCHEMA_NAME);
        b.HasKey(x => x.Id);

        // Alternate key — the composite FK target for allocations.
        b.HasAlternateKey(x => new { x.GroupId,  x.Id });
        b.Property(x=>x.GroupId).ValueGeneratedNever();


        b.Property(x => x.Location).IsRequired().HasMaxLength(300);
        b.Property(x => x.DateFrom).HasColumnType("date");
        b.Property(x => x.DateTo).HasColumnType("date");




        b.HasIndex(x => new {x.GroupId, x.TourId, x.DateFrom });

        b.ToTable(t => t.HasCheckConstraint(
            "CK_Trips_DateRange", """ "DateTo" >= "DateFrom" """));
    }
}