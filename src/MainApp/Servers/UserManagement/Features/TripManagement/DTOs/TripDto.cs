using Tp.Contracts;

namespace Tp.TripManagement.Cqrs.Dtos;


public record TripReadDto(Guid Id, string Location, DateOnly DateFrom, DateOnly DateTo, TripAllocSummaryDto Allocs);
public record TripWriteDto(Guid Id, string Location, DateOnly DateFrom, DateOnly DateTo) : IHasId;
public record TripAllocSummaryDto(Guid TripId, int RoomCount, int MemberCount);