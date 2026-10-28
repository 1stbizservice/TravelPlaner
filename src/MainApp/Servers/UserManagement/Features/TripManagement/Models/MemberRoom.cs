using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tp.Contracts.Group;
using Tp.GroupManagement.Entity;
namespace Tp.TripManagement.Models;
public class MemberRoom : IGroupScopedEntity
{
    public Guid GroupMemberId { get; private set; }
    public Guid RoomId { get; private set; }

    public Guid GroupId {get; private set;}

    public Room Room { get; private set; } = null!;

}

public class MemberRoomConfiguration : IEntityTypeConfiguration<MemberRoom>
{
    public void Configure(EntityTypeBuilder<MemberRoom> b)
    {
        b.ToTable("MemberRoom",TripModel.SCHEMA_NAME);
        b.HasAlternateKey(x => new { x.GroupId,  x.GroupMemberId, x.RoomId });
        b.Property(x=>x.GroupId).ValueGeneratedNever();

        b.HasKey(x => new { x.RoomId, x.GroupMemberId });
        b.HasIndex(x => new { x.RoomId, x.GroupMemberId });
    }
}