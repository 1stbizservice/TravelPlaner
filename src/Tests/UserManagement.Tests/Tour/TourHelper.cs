using Tp.TripManagement.Data;
using Tp.TripManagement.Models;

namespace Tp.UserManagement.Tests.TourManagement;

public static class TourHelper
{
 public static void ModifyTourEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Entry(tour).Property(t=> t.Name).CurrentValue = "New tour name";
        dbContext.Entry(trip).Property(t=> t.Location).CurrentValue = "New trip location";
        dbContext.Entry(room).Property(t=> t.Name).CurrentValue = "New room name";
    }
    public static void AddTourEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Tours.Add(tour); dbContext.Trips.Add(trip); dbContext.Rooms.Add(room);
    }
    public static void DeleteTourEntities(TripDbContext dbContext, Tour tour, Trip trip, Room room)
    {
        dbContext.Tours.Remove(tour); dbContext.Trips.Remove(trip); dbContext.Rooms.Remove(room);
    }
    public static (Tour,Trip,Room) InitTourEntities()
    {
        var tour = new Tour("Tour 1");
        var trip = new Trip("Location trip", new DateOnly(), new DateOnly(), tour.Id);
        var room = new Room("Room 1", trip.Id);
        return (tour, trip, room);
    }
}