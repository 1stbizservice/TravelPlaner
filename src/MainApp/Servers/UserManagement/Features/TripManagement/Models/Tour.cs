using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tp.EF.AuditingConfig;
using Tp.GroupManagement.GroupScoped;

namespace Tp.TripManagement.Models;
public enum TourStatus
{
    Planning = 1,
    OnGoing  = 2,
    Archived = 3
}

public class Tour(string name) : IAuditable, IGSEntity
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid GroupId {get;private set;}
    public int OwnerId { get; private set; }          // user Id
    public string Name { get; private set; } = name;
    public TourStatus Status { get; private set; } = TourStatus.Planning;
    private readonly List<Trip> _trips = [];
    public IReadOnlyCollection<Trip> Trips => _trips;

    public DateTime CreatedAt { get;set; }
    public int CreatedBy { get;set; }
    public DateTime ModifiedAt  { get;set; }
    public int ModifiedBy  { get;set; }

    public string ImageUrl {get;set;} = string.Empty;
    public DateTime? DeletedAt { get; set ; } = null;
    public Guid? DeletionId { get; set; } = null;
}

public class TourConfiguration : IEntityTypeConfiguration<Tour>
{
    public void Configure(EntityTypeBuilder<Tour> b)
    {
        b.ToTable("Tours", TripModel.SCHEMA_NAME);

        b.HasAlternateKey(x => new { x.GroupId,  x.Id });
        b.Property(x=>x.GroupId).ValueGeneratedNever();


        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.OwnerId).IsRequired();
        b.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        b.HasIndex(x => new { x.GroupId, x.Id, x.OwnerId, x.Status });

        b.ToTable(t => t.HasCheckConstraint(
            "CK_Tours_Status",
            """ "Status" IN ('Planning','OnGoing','Archived') """));
    }
}

