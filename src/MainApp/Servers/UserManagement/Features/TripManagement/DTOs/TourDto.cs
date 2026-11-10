using Tp.TripManagement.Models;

namespace Tp.TripManagement.Cqrs.Dtos;
public record TourReadDto (Guid Id, string ImageUrl, string Name, TourStatus Status, DateTime CreatedAt, int Trips, DateOnly? FirstDateFrom, DateOnly? LastDateTo );

public record TourCreateDto(string Name, TourStatus Status);