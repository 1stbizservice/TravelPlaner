using Tp.Contracts;
using Tp.TripManagement.Models;

namespace Tp.TripManagement.Cqrs.Dtos;
public record TourReadDto (Guid Id, string ImageUrl, string Name, TourStatus Status, DateTime CreatedAt, int Trips, DateOnly? FirstDateFrom, DateOnly? LastDateTo );


public record TourWriteDto(Guid Id, string Name, TourStatus Status, ChangeSet<TripWriteDto> Trips, IReadOnlyDictionary<Guid, ChangeSet<RoomWriteDto>> Rooms);