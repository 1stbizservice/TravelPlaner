using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tp.GroupManagement.GroupScoped;
namespace Tp.TripManagement.Models;
public class Room(string name, Guid tripId, int capacity = 2): IGSEntity
{
    public Guid GroupId {get; private set;}
     public DateTime? DeletedAt { get; set ; } = null;
    public Guid? DeletionId { get; set; } = null;

    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid TripId { get; private set; } = tripId;
    public string Name { get; private set; } = name;
    public int Capacity { get; private set; } = capacity;

    public Trip Trip { get; private set; } = null!;

    private readonly List<MemberRoom> _members = [];
    public IReadOnlyCollection<MemberRoom> Members => _members;

    public int MemberCount => _members.Count;

}
public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> b)
    {
        b.ToTable("Rooms", TripModel.SCHEMA_NAME);
        b.HasKey(x => x.Id);

        b.HasAlternateKey(x => new { x.GroupId,  x.Id });
        b.Property(x=>x.GroupId).ValueGeneratedNever();


        b.Property(x => x.Name).IsRequired().HasMaxLength(100);
        b.Property(x => x.Capacity).HasDefaultValue(2);



        b.HasIndex(x => new { x.TripId, x.Name }).IsUnique();

        b.ToTable(t => t.HasCheckConstraint(
            "CK_Rooms_Capacity", """ "Capacity" > 0 """));
        b.ToTable(t => t.HasCheckConstraint(
            "CK_Rooms_Capacity_Upper", """ "Capacity" <= 10 """));
    }
}