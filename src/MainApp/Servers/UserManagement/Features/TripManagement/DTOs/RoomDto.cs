using Tp.Contracts;

namespace Tp.TripManagement.Cqrs.Dtos;

public record RoomReadDto(Guid Id, string Name, IEnumerable<Guid> MemberIds);
public record RoomWriteDto(Guid Id, string Name, IReadOnlyList<Guid> MemberIds) : IHasId;