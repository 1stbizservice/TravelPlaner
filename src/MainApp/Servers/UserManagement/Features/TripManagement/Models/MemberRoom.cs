using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tp.GroupManagement.GroupScoped;
namespace Tp.TripManagement.Models;
public class MemberRoom : IGSEntity
{
    private MemberRoom() { }
    public MemberRoom(Room room, Guid groupMemberId)
    {
        Room = room;
        RoomId = room.Id;
        TripId = room.TripId;
        GroupMemberId = groupMemberId;
    }

    public Guid GroupMemberId { get; private set; }
    public Guid RoomId { get; private set; }

    public Guid GroupId {get; private set;}
     public DateTime? DeletedAt { get; set ; } = null;
    public Guid? DeletionId { get; set; } = null;

    public Guid TripId {get; private set;}

    public  Room Room { get; private set; }= null!;

    public void MoveTo(Room target)
    {
        if (target.TripId != TripId) throw new InvalidOperationException("Room is in another trip");
        Room = target;
        RoomId = target.Id;
    }
}

public class MemberRoomConfiguration : IEntityTypeConfiguration<MemberRoom>
{
    public void Configure(EntityTypeBuilder<MemberRoom> b)
    {
        b.ToTable("MemberRoom",TripModel.SCHEMA_NAME);
        b.HasKey(x => new { x.GroupId, x.TripId, x.GroupMemberId });
        b.Property(x=>x.GroupId).ValueGeneratedNever();
    }
}