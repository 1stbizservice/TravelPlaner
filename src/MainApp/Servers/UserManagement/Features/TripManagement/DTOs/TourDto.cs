using Tp.TripManagement.Models;

namespace Tp.TripManagement.Cqrs.Dtos;
public record TourDto (Guid Id, string ImageUrl, string Name, TourStatus Status, DateTime CreatedAt, int Trips, DateOnly? FirstDateFrom, DateOnly? LastDateTo );