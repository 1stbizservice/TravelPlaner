namespace Tp.TripManagement.Cqrs.Dtos;

public record TourStatDto(int Total, int OnGoing, int Planning, int Archived, DateTime? LastAdded );