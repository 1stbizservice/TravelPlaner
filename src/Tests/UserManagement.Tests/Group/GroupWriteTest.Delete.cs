using System.Net;
using System.Net.Http.Json;
using Dapper;
using Npgsql;
using Tp.Contracts;
using Tp.Cqrs.Common.Queries;
using Tp.GroupManagement.Dto;
using Tp.Policies;
using Tp.UserManagement.Models.App;
using Tp.UserManagement.Tests.Infrastructure;
using Tp.UserManagement.Tests.TourManagement;
using static Tp.UserManagement.Tests.TourManagement.TourHelper;

namespace Tp.UserManagement.Tests.GroupManagement;

public partial class GroupWriteTest
{
    private static async Task<Guid> CreateGroupAsync(HttpClient client, params string[] names)
    {
        var res = await PostGroupAsync(client, CastChangeSet(added: [.. names.Select(NewMemberByName)]));
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        return (await res.Content.ReadFromJsonAsync<GroupCreatedDto>())!.Id;
    }
    /// <summary>The group row's soft-delete stamp, deleted or not.</summary>
    public static async Task<DeletionStamp> GroupStampAsync(string connStr, Guid groupId)
    {
        await using var conn = new NpgsqlConnection(connStr);
        return await conn.QuerySingleAsync<DeletionStamp>("""
            select "Id", "Name", "DeletedAt", "DeletionId" from appgroup."Groups" where "Id" = @groupId
            """, new { groupId });
    }

    /// <summary>Every member row of the group (deleted ones included), ordered by name.</summary>
    public static async Task<List<DeletionStamp>> MemberStampsAsync(string connStr, Guid groupId)
    {
        await using var conn = new NpgsqlConnection(connStr);
        var rows = await conn.QueryAsync<DeletionStamp>("""
            select "Id", "Name", "DeletedAt", "DeletionId" from appgroup."Members"
            where "GroupId" = @groupId order by "Name"
            """, new { groupId });
        return [.. rows];
    }
    [Fact]
    public async Task Create_and_delete_group_satisfy_permission()
    {
        var (owner, client, groupId, members) = await OwnerWithGroupAsync(["Ann", "Bob", "Carl"]);
        var primary = await App.CreateUserAsync("primary@mail.com", role: AppMemberRole.PRIMARY, name: "Primary");
        var participant = await App.CreateUserAsync("participant@mail.com", role: AppMemberRole.PARTICIPANT, name: "Participant");
        await LinkAsync(MemberOfName(members, "Ann").Id, primary.Id, AppMemberRole.PRIMARY);
        await LinkAsync(MemberOfName(members, "Bob").Id, participant.Id, AppMemberRole.PARTICIPANT);

        (client, _) = await App.AuthenticatedClientAsync(participant);
        var res = await DeleteGroupAsync(client, groupId);
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);

        (client, _) = await App.AuthenticatedClientAsync(primary);
        res = await DeleteGroupAsync(client, groupId);
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);

        (client, _) = await App.AuthenticatedClientAsync(owner);
        res = await DeleteGroupAsync(client, groupId);
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);

        var page = await client.GetFromJsonAsync<PageResultDto<GroupReadDto>>(
        $"/api/Group?PageNumber=1&PageSize=50");

        var groups = page!.Payload
                              .OrderBy(g => g.Name).ToList();

        Assert.Empty(groups);


        var count = await GroupsOwnedInDbAsync(owner.Id);
        Assert.Equal(0, count);

        res = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, $"/api/Group/{groupId}/Members?PageNumber=1&PageSize=50"));
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
    }

    private sealed record DeleteWorld(Guid GroupId, List<GroupMemberRow> Members, TourSeed Tour, Dictionary<string, AppUser> Users);
    private static readonly TourRows SeededRows = new(1, 2, 4, 8);

     /// <summary>
    /// Owner + "Pri" (PRIMARY, linked to a user) + "Par" (PARTICIPANT, linked) + "Ann" (not linked),
    /// with one seeded tour where every member has a room in both trips: TourRows(1, 2, 4, 8).
    /// </summary>
    private async Task<DeleteWorld> SeedWorld4DeleteAsync(string tag = "a", UserTier tier = UserTier.BASIC)
    {
        var (owner, _, groupId, members) = await OwnerWithGroupAsync(["Pri", "Par", "Ann"], tier, $"owner-{tag}@mail.com");
        var primary = await App.CreateUserAsync($"primary-{tag}@mail.com", role: AppMemberRole.PRIMARY);
        var participant = await App.CreateUserAsync($"participant-{tag}@mail.com");
        await LinkAsync(MemberOfName(members, "Pri").Id, primary.Id, AppMemberRole.PRIMARY);
        await LinkAsync(MemberOfName(members, "Par").Id, participant.Id, AppMemberRole.PARTICIPANT);

        members = await MembersInDbAsync(groupId);
        var tour = await App.SeedTourAsync(groupId, owner.Id, [.. members.Select(m => m.Id)], SeededRows.Trips, 2);
        Assert.Equal(SeededRows, await App.TourRowsAsync(groupId));   // guards the seed itself

        return new DeleteWorld(groupId, members, tour, new()
        {
            ["owner"] = owner, ["primary"] = primary, ["participant"] = participant,
        });
    }
    private async Task<HttpClient> ClientOfAsync(AppUser user) => (await App.AuthenticatedClientAsync(user)).Item1;

    private async Task AssertGroupUntouchedAsync(Guid groupId, TourRows expectedRows)
    {
        var connStr = App.ConnectionString;
        Assert.Null((await GroupStampAsync(connStr, groupId)).DeletedAt);
        Assert.All(await MemberStampsAsync(connStr, groupId), m => Assert.Null(m.DeletedAt));
        Assert.Equal(expectedRows, await App.TourRowsAsync(groupId));
    }

    //"FullyQualifiedName~Delete_group_removes_its_whole_tour"
    [Fact]
    public async Task Delete_group_removes_its_whole_tour()
    {
        var w = await SeedWorld4DeleteAsync();

        var res = await DeleteGroupAsync(await ClientOfAsync(w.Users["owner"]), w.GroupId);

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.Equal(TourRows.None, await App.TourRowsAsync(w.GroupId));
    }
    //"FullyQualifiedName~Delete_group_keeps_other_groups_tours"
    [Fact]
    public async Task Delete_group_keeps_other_groups_tours()
    {
        var a = await SeedWorld4DeleteAsync("a");
        var b = await SeedWorld4DeleteAsync("b");                                   // another owner

        var ownerA = await ClientOfAsync(a.Users["owner"]);
        var siblingId = await CreateGroupAsync(ownerA, "Zed");                 // same owner, second group
        var siblingMembers = await MembersInDbAsync(siblingId);
        await App.SeedTourAsync(siblingId, a.Users["owner"].Id, [.. siblingMembers.Select(m => m.Id)]);
        var siblingRows = await App.TourRowsAsync(siblingId);

        var res = await DeleteGroupAsync(ownerA, a.GroupId);

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        await AssertGroupUntouchedAsync(b.GroupId, SeededRows);
        await AssertGroupUntouchedAsync(siblingId, siblingRows);
    }

    //"FullyQualifiedName~Delete_group_stamps_group_and_live_members_with_one_deletion"
    [Fact]
    public async Task Delete_group_stamps_group_and_live_members_with_one_deletion()
    {
        var w = await SeedWorld4DeleteAsync();
        var owner = await ClientOfAsync(w.Users["owner"]);
        var ann = MemberOfName(w.Members, "Ann");
        var connStr = App.ConnectionString;

        var res = await PatchGroupAsync(owner, w.GroupId, CastChangeSet(deleted: [ann.Id]));   // removed earlier
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        var annBefore = (await MemberStampsAsync(connStr, w.GroupId)).Single(m => m.Id == ann.Id);

        res = await DeleteGroupAsync(owner, w.GroupId);
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);

        var group = await GroupStampAsync(connStr, w.GroupId);
        Assert.NotNull(group.DeletedAt);
        Assert.NotNull(group.DeletionId);

        var members = await MemberStampsAsync(connStr, w.GroupId);
        Assert.All(members.Where(m => m.Id != ann.Id), m =>
        {
            Assert.Equal(group.DeletionId, m.DeletionId);
            Assert.Equal(group.DeletedAt, m.DeletedAt);
        });

        var annAfter = members.Single(m => m.Id == ann.Id);
        Assert.Equal(annBefore, annAfter);                                     // history not overwritten
        Assert.NotEqual(group.DeletionId, annAfter.DeletionId);
    }
    //"FullyQualifiedName~Delete_group_without_tour_succeeds"
    [Fact]
    public async Task Delete_group_without_tour_succeeds()
    {
        var (_, client, groupId, _) = await OwnerWithGroupAsync(["Ann"]);

        var res = await DeleteGroupAsync(client, groupId);
        var connStr = App.ConnectionString;

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.NotNull((await GroupStampAsync(connStr, groupId)).DeletedAt);
        Assert.Equal(TourRows.None, await App.TourRowsAsync(groupId));
    }

    //"FullyQualifiedName~Delete_group_frees_tier_slot_and_leaves_lists"
    [Fact]
    public async Task Delete_group_frees_tier_slot_and_leaves_lists()
    {
        // BASIC owns at most 5 groups.
        var (owner, client, firstId, _) = await OwnerWithGroupAsync(["Ann"]);
        for (var i = 0; i < 4; i++) await CreateGroupAsync(client, "Ann");
        client = await ClientOfAsync(owner);
        await AssertTierLimitAsync(await PostGroupAsync(client, CastChangeSet()));

        var res = await DeleteGroupAsync(client, firstId);
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);

        client = await ClientOfAsync(owner);
        var page = await client.GetFromJsonAsync<PageResultDto<GroupReadDto>>("/api/Group?PageNumber=1&PageSize=50");
        Assert.DoesNotContain(page!.Payload, g => g.Id == firstId);
        var stat = await client.GetFromJsonAsync<GroupReadStatDto>("/api/Group/Stat");
        Assert.Equal(4, stat!.GroupsCount);

        await CreateGroupAsync(client, "Bob");                                 // the freed slot is usable
        stat = await client.GetFromJsonAsync<GroupReadStatDto>("/api/Group/Stat");
        Assert.Equal(5, stat!.GroupsCount);
    }

    // ───────────── Security ─────────────
    //"FullyQualifiedName~Delete_group_rejects_everyone_but_the_owner_and_changes_nothing"
    [Fact]
    public async Task Delete_group_rejects_everyone_but_the_owner_and_changes_nothing()
    {
        var w = await SeedWorld4DeleteAsync("a");
        var other = await SeedWorld4DeleteAsync("b");
        var stranger = await App.CreateUserAsync("stranger@mail.com");

        var attempts = new (string who, Func<Task<HttpClient>> client, HttpStatusCode expected)[]
        {
            ("primary",          () => ClientOfAsync(w.Users["primary"]),     HttpStatusCode.Forbidden),
            ("participant",      () => ClientOfAsync(w.Users["participant"]), HttpStatusCode.Forbidden),
            ("non-member",       () => ClientOfAsync(stranger),               HttpStatusCode.Forbidden),
            ("other group owner", () => ClientOfAsync(other.Users["owner"]),  HttpStatusCode.Forbidden),
            ("anonymous",        () => Task.FromResult(App.AnonymousClient()), HttpStatusCode.Unauthorized),
        };

        var failures = new List<string>();
        foreach (var (who, makeClient, expected) in attempts)
        {
            var res = await DeleteGroupAsync(await makeClient(), w.GroupId);
            if (res.StatusCode != expected) failures.Add($"{who}: expected {(int)expected}, got {(int)res.StatusCode}");
        }

        Assert.Empty(failures);
        await AssertGroupUntouchedAsync(w.GroupId, SeededRows);
    }
    //"FullyQualifiedName~Deleted_group_locks_out_every_former_member"
    [Fact]
    public async Task Deleted_group_locks_out_every_former_member()
    {
        var w = await SeedWorld4DeleteAsync();
        var res = await DeleteGroupAsync(await ClientOfAsync(w.Users["owner"]), w.GroupId);
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);

        var id = w.GroupId;
        var calls = new (string route, Func<HttpClient, Task<HttpResponseMessage>> send)[]
        {
            ("GET group",       c => c.GetAsync($"/api/Group/{id}")),
            ("GET members",     c => c.GetAsync($"/api/Group/{id}/Members?PageNumber=1&PageSize=10")),
            ("GET my member",   c => c.GetAsync($"/api/Group/{id}/Member")),
            ("PATCH group",     c => PatchGroupAsync(c, id, CastChangeSet())),
            ("DELETE group",    c => DeleteGroupAsync(c, id)),
            ("GET tours",       c => c.GetAsync($"/api/Tour/{id}?pageSize=10&pageNumber=1")),
            ("GET tour stat",   c => c.GetAsync($"/api/Tour/{id}/Stat")),
        };

        var failures = new List<string>();
        foreach (var who in new[] { "owner", "primary", "participant" })
        {
            var client = await ClientOfAsync(w.Users[who]);
            foreach (var (route, send) in calls)
            {
                var status = (await send(client)).StatusCode;
                if (status != HttpStatusCode.Forbidden) failures.Add($"{who} → {route}: {(int)status}");
            }
        }

        Assert.Empty(failures);
    }

    //"FullyQualifiedName~Delete_another_groups_id_is_forbidden"
    [Fact]
    public async Task Delete_another_groups_id_is_forbidden()
    {
        var a = await SeedWorld4DeleteAsync("a");
        var b = await SeedWorld4DeleteAsync("b");

        var res = await DeleteGroupAsync(await ClientOfAsync(a.Users["owner"]), b.GroupId);

        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
        await AssertGroupUntouchedAsync(b.GroupId, SeededRows);
    }

    // ───────────── Race conditions (looped: timing differs per run) ─────────────
    private const int RaceRounds = 10;

    //"FullyQualifiedName~Concurrent_double_delete_gives_exactly_one_success"
    [Fact]
    public async Task Concurrent_double_delete_gives_exactly_one_success()
    {
        // Likely fails: both requests pass GSMiddleware; the second waits on FOR UPDATE,
        // then SingleAsync finds no live group and throws → 500 instead of 403.
        var owner = await App.CreateUserAsync("owner@mail.com", role: AppMemberRole.PRIMARY, tier: UserTier.ULTRA);

        for (var round = 0; round < RaceRounds; round++)
        {
            var client = await ClientOfAsync(owner);
            var groupId = await CreateGroupAsync(client, "Ann", "Bob");
            var members = await MembersInDbAsync(groupId);
            await App.SeedTourAsync(groupId, owner.Id, [.. members.Select(m => m.Id)]);

            var codes = await ApiHelper.FireTogetherAsync(
                () => DeleteGroupAsync(client, groupId),
                () => DeleteGroupAsync(client, groupId));

            Array.Sort(codes);
            Assert.True(codes.SequenceEqual([HttpStatusCode.NoContent, HttpStatusCode.Forbidden]),
                $"round {round}: got {string.Join(", ", codes.Select(c => (int)c))}");
            var connStr = App.ConnectionString;
            var group = await GroupStampAsync(connStr, groupId);
            Assert.All(await MemberStampsAsync(connStr, groupId), m => Assert.Equal(group.DeletionId, m.DeletionId));   // one delete wrote
            Assert.Equal(TourRows.None, await App.TourRowsAsync(groupId));
        }
    }
    //"FullyQualifiedName~Concurrent_delete_and_member_removal_never_errors"
    [Fact]
    public async Task Concurrent_delete_and_member_removal_never_errors()
    {
        var owner = await App.CreateUserAsync("owner@mail.com", role: AppMemberRole.PRIMARY, tier: UserTier.ULTRA);

        for (var round = 0; round < RaceRounds; round++)
        {
            var client = await ClientOfAsync(owner);
            var groupId = await CreateGroupAsync(client, "Ann", "Bob");
            var members = await MembersInDbAsync(groupId);
            await App.SeedTourAsync(groupId, owner.Id, [.. members.Select(m => m.Id)]);
            var ann = MemberOfName(members, "Ann");

            var codes = await ApiHelper.FireTogetherAsync(
                () => DeleteGroupAsync(client, groupId),
                () => PatchGroupAsync(client, groupId, CastChangeSet(deleted: [ann.Id])));

            // DELETE always wins in the end; PATCH either ran first (204) or found the group gone (403).
            Assert.Equal(HttpStatusCode.NoContent, codes[0]);
            Assert.Contains(codes[1], new[] { HttpStatusCode.NoContent, HttpStatusCode.Forbidden });
            var connStr = App.ConnectionString;

            Assert.NotNull((await GroupStampAsync(connStr, groupId)).DeletedAt);
            Assert.All(await MemberStampsAsync(connStr, groupId), m => Assert.NotNull(m.DeletedAt));
            Assert.Equal(TourRows.None, await App.TourRowsAsync(groupId));
        }
    }

}