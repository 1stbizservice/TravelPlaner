using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tp.GroupManagement.Service;
using Tp.TripManagement.Data;
using Tp.TripManagement.Models;
using Tp.TripManagement.Services;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.GroupManagement.Tests;

[Collection(ApiCollection.Name)]
[Trait("Category", "GroupScopedTest")]
public class GroupScopedTest(TestFactory app) : DbTestBase(app)
{
    [Fact]
    public async Task Set_scoped_groupId_then_modify_groupId_throw_sync()
    {
        //Arrange
        //get and set scope;
        await using var scope =  App.NewDbScope();
        var services = scope.Services;
        var groupScopeContext = services.GetRequiredService<IGroupScopeContext>();
        var tourDbCtx = services.GetRequiredService<TripDbContext>();
        var groupId1 = Guid.NewGuid(); var groupMemberId1  = Guid.NewGuid();
        groupScopeContext.Set(groupId1, groupMemberId1);
        //Act-1, add Tour, Trip, Room without GroupId;
        var tour = new Tour("Group 1");
        var trip = new Trip("Location trip", new DateOnly(), new DateOnly(), tour.Id);
        var room = new Room("Room 1", trip.Id);

        tourDbCtx.Tours.Add(tour); tourDbCtx.Trips.Add(trip); tourDbCtx.Rooms.Add(room);
        tourDbCtx.SaveChanges();

        var groupScopedId = (await tourDbCtx.Tours.Where(t => t.GroupId == groupId1).FirstOrDefaultAsync())?.GroupId;
        Assert.NotNull(groupScopedId);

        groupScopedId = (await tourDbCtx.Trips.Where(t => t.GroupId == groupId1).FirstOrDefaultAsync())?.GroupId;
        Assert.NotNull(groupScopedId);

         groupScopedId = (await tourDbCtx.Rooms.Where(t => t.GroupId == groupId1).FirstOrDefaultAsync())?.GroupId;
        Assert.NotNull(groupScopedId);

        //Act-2, set groupScopedId to groupId2, modify Tour, Trip, Room (scoped to groupId1), expect to throw
        var groupId2 = Guid.NewGuid(); var groupMemberId2  = Guid.NewGuid();

        groupScopeContext.Set(groupId2, groupMemberId2);
        tour.Name = "New tour name";
        trip.Location = "New trip location";
        room.Name = "New room location";

        var exception =  Assert.ThrowsAny<Exception>( () =>
        {
            tourDbCtx.SaveChanges();
        });
        Console.WriteLine(exception.Message);

    }

     [Fact]
    public async Task Set_scoped_groupId_then_modify_groupId_throw_async()
     {
        //Arrange
        //get and set scope;
        await using var scope =  App.NewDbScope();
        var services = scope.Services;
        var groupScopeContext = services.GetRequiredService<IGroupScopeContext>();
        var tourDbCtx = services.GetRequiredService<TripDbContext>();
        var groupId1 = Guid.NewGuid(); var groupMemberId1  = Guid.NewGuid();
        groupScopeContext.Set(groupId1, groupMemberId1);
        //Act-1, add Tour, Trip, Room without GroupId;
        var tour = new Tour("Group 1");
        var trip = new Trip("Location trip", new DateOnly(), new DateOnly(), tour.Id);
        var room = new Room("Room 1", trip.Id);

        tourDbCtx.Tours.Add(tour); tourDbCtx.Trips.Add(trip); tourDbCtx.Rooms.Add(room);
        await tourDbCtx.SaveChangesAsync();

        var groupScopedId = (await tourDbCtx.Tours.Where(t => t.GroupId == groupId1).FirstOrDefaultAsync())?.GroupId;
        Assert.NotNull(groupScopedId);

        groupScopedId = (await tourDbCtx.Trips.Where(t => t.GroupId == groupId1).FirstOrDefaultAsync())?.GroupId;
        Assert.NotNull(groupScopedId);

         groupScopedId = (await tourDbCtx.Rooms.Where(t => t.GroupId == groupId1).FirstOrDefaultAsync())?.GroupId;
        Assert.NotNull(groupScopedId);

        //Act-2, set groupScopedId to groupId2, modify Tour, Trip, Room (scoped to groupId1), expect to throw
        var groupId2 = Guid.NewGuid(); var groupMemberId2  = Guid.NewGuid();

        groupScopeContext.Set(groupId2, groupMemberId2);
        tour.Name = "New tour name";
        trip.Location = "New trip location";
        room.Name = "New room location";

        var exception =  await Assert.ThrowsAnyAsync<Exception>(async () =>
        {
        await tourDbCtx.SaveChangesAsync();
        });
        Console.WriteLine(exception.Message);

    }
}