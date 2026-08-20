using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Tp.TripManagement.Models;
public class MemberRoomTrip
{
    public Guid TourId { get; private set; }
    public Guid TripId { get; private set; }
    public Guid MemberId { get; private set; }
    public Guid RoomId { get; private set; }

    public Trip Trip { get; private set; } = null!;
    public Member Member { get; private set; } = null!;
    public Room Room { get; private set; } = null!;
}

public class MemberRoomTripConfiguration : IEntityTypeConfiguration<MemberRoomTrip>
{
    public void Configure(EntityTypeBuilder<MemberRoomTrip> b)
    {
        b.ToTable("MemberRoomTrips",TripModel.SCHEMA_NAME);

        // Enforces: at most one room per member per trip.
        b.HasKey(x => new { x.TripId, x.MemberId });

        // Trip must belong to the stated tour.
        b.HasOne(x => x.Trip)
            .WithMany(t => t.Allocations)
            .HasForeignKey(x => new { x.TripId, x.TourId })
            .HasPrincipalKey(t => new { t.Id, t.TourId })
            .OnDelete(DeleteBehavior.Cascade);

        // Member must belong to the same tour.
        b.HasOne(x => x.Member)
            .WithMany(m => m.Allocations)
            .HasForeignKey(x => new { x.MemberId, x.TourId })
            .HasPrincipalKey(m => new { m.Id, m.TourId })
            .OnDelete(DeleteBehavior.Restrict);

        // Room must belong to that same trip.
        b.HasOne(x => x.Room)
            .WithMany(r => r.Allocations)
            .HasForeignKey(x => new { x.RoomId, x.TripId })
            .HasPrincipalKey(r => new { r.Id, r.TripId })
            .OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => x.RoomId);
        b.HasIndex(x => new { x.TourId, x.MemberId });
    }
}