using Dapper;
using Microsoft.Data.SqlClient;
using Npgsql;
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
        var sql = $"""
            INSERT INTO apptour."Tours" ("Id","GroupId","OwnerId","Name","Status","ImageUrl", "CreatedAt","CreatedBy","ModifiedAt","ModifiedBy")
            VALUES (@Id, @GroupId, @OwnerId, @Name, 'Planning', '', now(), @OwnerId, now(), @OwnerId)
        """;
        using var conn = new NpgsqlConnection(app.ConnectionString);
        var result = await conn.ExecuteAsync(sql, new
        {
            Id = Guid.NewGuid(), GroupId = groupId, OwnerId = ownerId, Name = name
        });

        sql = """
            select "Id" from apptour."Tours" limit 1;
        """;
        var tourId = await conn.ExecuteScalarAsync<Guid>(sql);
        return tourId;
    }

    public static async Task<Guid> CreateTripAsync(this TpApiFactory app, Guid groupId, Guid tourId,
        DateTime dateFrom, DateTime dateTo, string location = "Hanoi")
    {
        // TODO(TP-47): same approach as CreateTourAsync → apptour."Trips"
        //   ("Id","GroupId","TourId","Location","DateFrom","DateTo","CreatedAt","CreatedBy","ModifiedAt","ModifiedBy")
        //   Check constraint: DateTo >= DateFrom.
        var sql = """
            insert into apptour."Trips"  ("Id","GroupId","TourId","Location","DateFrom","DateTo", "CreatedAt","ModifiedAt", "CreatedBy", "ModifiedBy")
            values (@Id, @GroupId, @TourId, @Location, @DateFrom, @DateTo, @CreatedAt, @ModifiedAt, 1, 1)
        """;
         using var conn = new NpgsqlConnection(app.ConnectionString);
        var result = await conn.ExecuteAsync(sql, new
        {
            Id = Guid.NewGuid(), GroupId = groupId, TourId = tourId, Location = location, DateFrom = dateFrom, DateTo = dateTo,
            CreatedAt = DateTime.UtcNow, ModifiedAt = DateTime.UtcNow
        });
         sql = """
            select "Id" from apptour."Trips" limit 1;
        """;
        var tripId = await conn.ExecuteScalarAsync<Guid>(sql);
        return tripId;

    }

    public static async Task<Guid> CreateRoomAsync(this TpApiFactory app, Guid groupId, Guid tripId, string name, int capacity = 2)
    {
        // TODO(TP-47): apptour."Rooms" ("Id","GroupId","TripId","Name","Capacity"); unique (TripId, Name).
         var sql = """
            insert into apptour."Rooms" ("Id","GroupId","TripId","Name","Capacity")
            values (@Id, @GroupId, @TripId, @Name, @Capacity);
        """;
         using var conn = new NpgsqlConnection(app.ConnectionString);
        var result = await conn.ExecuteAsync(sql, new
        {
            Id = Guid.NewGuid(), GroupId = groupId, TripId = tripId, Name = name, Capacity = capacity,
        });
         sql = """
            select "Id" from apptour."Rooms" limit 1;
        """;
        var roomId = await conn.ExecuteScalarAsync<Guid>(sql);
        return roomId;
    }

    /// <summary>Puts a member into a room. Used by the TP-22 tests (one room per member per trip).</summary>
    public static async Task AssignMemberToRoomAsync(this TpApiFactory app, Guid groupId, Guid roomId, Guid memberId)
    {
        // TODO(TP-47): apptour."MemberRoom" ("RoomId","GroupMemberId","GroupId") — plus "TripId" if TP-22 adds it.
        // Let a unique-violation bubble up: the TP-22 tests assert on it (PostgresException.SqlState == "23505").
        var sql = """
            insert into apptour."MemberRoom" ("RoomId","GroupMemberId","GroupId")
            values (@RoomId, @GroupMemberId, @GroupId);
        """;
         using var conn = new NpgsqlConnection(app.ConnectionString);
        var result = await conn.ExecuteAsync(sql, new
        {
            GroupMemberId = memberId, GroupId = groupId, RoomId = roomId
        });


    }
}
