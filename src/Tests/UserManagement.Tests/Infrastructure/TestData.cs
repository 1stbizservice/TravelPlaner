using Tp.GroupManagement.Models.Group;
using Tp.UserManagement.Models.App;
namespace Tp.UserManagement.Tests.Infrastructure;

/// <param name="Id">Group id.</param>
/// <param name="OwnerMemberId">The owner's row in appgroup."Members" — pass it to DbScope.AsMember.</param>
/// <param name="MemberIdByUserId">UserId → member id, for every member incl. the owner.</param>

/// <summary>
/// Builds the data a test needs, in as few lines as possible. Every helper writes to the real database.
/// Keep helpers dumb: no business rules here — those are what the tests check.
/// </summary>
public static class TestData
{
    /// <summary>A group owned by <paramref name="owner"/> (as PRIMARY member) with the given PARTICIPANT members.</summary>
    public static async Task<AppGroup> CreateGroupAsync(this TpApiFactory app, AppUser owner, int memebersLength, params AppUser[] participants)
    {
       var group = new AppGroup()
       {
           Id = Guid.NewGuid(), Name = "Test new group", Description = "New group description", OwnerId = owner.Id

       };
       group.Members = [.. Enumerable.Range(0, memebersLength).Select(i => {

        int? index =  participants.Length > i ? i : null;
           return  new AppGroupMember() { Id = Guid.NewGuid(), GroupId = group.Id
           , GroupRole =  Contracts.Group.AppMemberRole.PARTICIPANT
           , Name = index is not null ? participants[i].DisplayName : $"Account_not_created_member[${i}]"
           , UserId = index is not null ? participants[i].Id : null
           };
       })];
       group.Members.Add(new AppGroupMember()
       {
          Id = Guid.NewGuid(), GroupId = group.Id, GroupRole = Contracts.Group.AppMemberRole.PRIMARY, Name = owner.DisplayName, UserId = owner.Id
       });
        var scope = app.NewDbScope();
        scope.GroupDb.Groups.Add(group);
        scope.GroupDb.Members.AddRange(group.Members);
        await scope.GroupDb.SaveChangesAsync();
       return group;
    }

    public static async Task<Guid> CreateTourAsync(this TpApiFactory app, Guid groupId, int ownerId, string name = "Test tour")
    {
        // TODO(TP-47): Tour has private setters and no factory method yet → insert with SQL (Dapper is available):
        //   INSERT INTO apptour."Tours" ("Id","GroupId","OwnerId","Name","Status","ImageUrl",
        //                                "CreatedAt","CreatedBy","ModifiedAt","ModifiedBy")
        //   VALUES (@Id, @GroupId, @OwnerId, @Name, 'Planning', '', now(), @OwnerId, now(), @OwnerId)
        //   (Status is stored as a string.) Use new NpgsqlConnection(app.ConnectionString).
        // When TP-42 adds Tour.Create(...), switch to DbScope.AsMember(...).TripDb so the interceptor runs too.
        await Task.CompletedTask;
        throw new NotImplementedException("TP-47: TestData.CreateTourAsync");
    }

    public static async Task<Guid> CreateTripAsync(this TpApiFactory app, Guid groupId, Guid tourId,
        DateOnly dateFrom, DateOnly dateTo, string location = "Hanoi")
    {
        // TODO(TP-47): same approach as CreateTourAsync → apptour."Trips"
        //   ("Id","GroupId","TourId","Location","DateFrom","DateTo","CreatedAt","CreatedBy","ModifiedAt","ModifiedBy")
        //   Check constraint: DateTo >= DateFrom.
        await Task.CompletedTask;
        throw new NotImplementedException("TP-47: TestData.CreateTripAsync");
    }

    public static async Task<Guid> CreateRoomAsync(this TpApiFactory app, Guid groupId, Guid tripId, string name, int capacity = 2)
    {
        // TODO(TP-47): apptour."Rooms" ("Id","GroupId","TripId","Name","Capacity"); unique (TripId, Name).
        await Task.CompletedTask;
        throw new NotImplementedException("TP-47: TestData.CreateRoomAsync");
    }

    /// <summary>Puts a member into a room. Used by the TP-22 tests (one room per member per trip).</summary>
    public static async Task AssignMemberToRoomAsync(this TpApiFactory app, Guid groupId, Guid roomId, Guid memberId)
    {
        // TODO(TP-47): apptour."MemberRoom" ("RoomId","GroupMemberId","GroupId") — plus "TripId" if TP-22 adds it.
        // Let a unique-violation bubble up: the TP-22 tests assert on it (PostgresException.SqlState == "23505").
        await Task.CompletedTask;
        throw new NotImplementedException("TP-47: TestData.AssignMemberToRoomAsync");
    }
}
