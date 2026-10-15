namespace Tp.TripManagement.Cqrs.Dtos;

public record TripDto(Guid Id, string Location, DateOnly DateFrom, DateOnly DateTo, TripAllocSummaryDto Allocs);

public record TripAllocSummaryDto(Guid TripId, int RoomCount, int MemberCount);