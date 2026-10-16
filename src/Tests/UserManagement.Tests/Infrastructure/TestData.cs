// [Claude.Agent] TP-47 template. Signatures are the contract the tests use; Minh writes the bodies.
namespace Tp.UserManagement.Tests.Infrastructure;

/// <param name="Id">Group id.</param>
/// <param name="OwnerMemberId">The owner's row in appgroup."Members" — pass it to DbScope.AsMember.</param>
/// <param name="MemberIdByUserId">UserId → member id, for every member incl. the owner.</param>
public sealed record TestGroup(Guid Id, Guid OwnerMemberId, IReadOnlyDictionary<int, Guid> MemberIdByUserId);

/// <summary>
/// Builds the data a test needs, in as few lines as possible. Every helper writes to the real database.
/// Keep helpers dumb: no business rules here — those are what the tests check.
/// </summary>
public static class TestData
{
    /// <summary>A group owned by <paramref name="owner"/> (as PRIMARY member) with the given PARTICIPANT members.</summary>
    public static async Task<TestGroup> CreateGroupAsync(this TpApiFactory app, TestUser owner, params TestUser[] participants)
    {
        // TODO(TP-47):
        // await using var db = app.NewDbScope();
        // var group = new AppGroup { OwnerId = owner.Id, Name = "Test group", Description = "", Members =
        // [
        //     new AppGroupMember { UserId = owner.Id, Name = owner.Email, GroupRole = AppMemberRole.PRIMARY },
        //     ..participants.Select(p => new AppGroupMember { UserId = p.Id, Name = p.Email, GroupRole = AppMemberRole.PARTICIPANT }),
        // ]};
        // db.GroupDb.Groups.Add(group); await db.GroupDb.SaveChangesAsync();
        //
        // ⚠ While PR #6 (TP-24, HasDefaultValue + PRIMARY = 0) is open, the owner may be saved as PARTICIPANT.
        //   Read the row back once and assert — a nice first proof that the harness catches real bugs.
        await Task.CompletedTask;
        throw new NotImplementedException("TP-47: TestData.CreateGroupAsync");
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
