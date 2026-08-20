using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Tp.TripManagement.Models;
public class Member
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid TourId { get; private set; }
    public string Name { get; private set; } = null!;
    public Guid? UserId { get; private set; }          // set once the invite is accepted

    public Tour Tour { get; private set; } = null!;

    private readonly List<MemberRoomTrip> _allocations = [];
    public IReadOnlyCollection<MemberRoomTrip> Allocations => _allocations;
}

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> b)
    {
        b.ToTable("Members", TripModel.SCHEMA_NAME);
        b.HasKey(x => x.Id);

        b.HasAlternateKey(x => new { x.Id, x.TourId });

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);

        b.HasOne(x => x.Tour)
            .WithMany(t => t.Members)
            .HasForeignKey(x => x.TourId)
            .OnDelete(DeleteBehavior.Cascade);

        // One AppUser can appear at most once per tour.
        b.HasIndex(x => new { x.TourId, x.UserId })
            .IsUnique()
            .HasFilter(""" "UserId" IS NOT NULL """);
    }
}