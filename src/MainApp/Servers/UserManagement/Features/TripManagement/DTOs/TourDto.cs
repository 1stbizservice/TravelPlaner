using Tp.TripManagement.Models;

namespace Tp.TripManagement.Cqrs.Dtos;
public record TourDto (Guid Id, string Name, TourStatus Status );