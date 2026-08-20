using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Tp.TripManagement.Models;
public class Room
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid TripId { get; private set; }
    public string Name { get; private set; } = null!;
    public int Capacity { get; private set; }

    public Trip Trip { get; private set; } = null!;

    private readonly List<MemberRoomTrip> _allocations = [];
    public IReadOnlyCollection<MemberRoomTrip> Allocations => _allocations;
}
public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> b)
    {
        b.ToTable("Rooms", TripModel.SCHEMA_NAME);
        b.HasKey(x => x.Id);

        b.HasAlternateKey(x => new { x.Id, x.TripId });

        b.Property(x => x.Name).IsRequired().HasMaxLength(100);
        b.Property(x => x.Capacity).HasDefaultValue(2);

        b.HasOne(x => x.Trip)
            .WithMany(t => t.Rooms)
            .HasForeignKey(x => x.TripId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => new { x.TripId, x.Name }).IsUnique();

        b.ToTable(t => t.HasCheckConstraint(
            "CK_Rooms_Capacity", """ "Capacity" > 0 """));
    }
}