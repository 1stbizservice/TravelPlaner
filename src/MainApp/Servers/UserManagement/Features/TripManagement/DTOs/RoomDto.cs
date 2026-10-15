namespace Tp.TripManagement.Cqrs.Dtos;

public record RoomDto(Guid Id, string Name, IEnumerable<Guid> MemberIds);