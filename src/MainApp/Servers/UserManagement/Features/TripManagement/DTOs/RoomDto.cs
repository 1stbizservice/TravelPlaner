namespace Tp.TripManagement.Cqrs.Dtos;

public record RoomReadDto(Guid Id, string Name, IEnumerable<Guid> MemberIds);

public record RoomCreateDto(string Name, IEnumerable<Guid> MemberIds);