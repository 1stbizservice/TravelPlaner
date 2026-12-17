using System.Net;
using System.Net.Http.Json;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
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
    // ───────────── Helpers ─────────────

    /// <summary>One MemberRoom row. Unique per (TripId, GroupMemberId), so the ORDER BY below is stable.</summary>
    private sealed record Assignment(Guid TripId, Guid RoomId, Guid GroupMemberId);

     /// <summary>Every room assignment of the group, read with raw SQL (no DbContext filters).</summary>
    private async Task<List<Assignment>> AssignmentsAsync(Guid groupId)
    {
        await using var conn = new NpgsqlConnection(App.ConnectionString);
        var rows = await conn.QueryAsync<Assignment>("""
            select "TripId", "RoomId", "GroupMemberId" from apptour."MemberRoom"
            where "GroupId" = @groupId
            order by "TripId", "GroupMemberId"
            """, new { groupId });
        return [.. rows];
    }
    /// <summary></summary>
    private static void AssertOnlyAssignmentsOfRemoved(List<Assignment> before, List<Assignment> after, params Guid[] removed)
    {
        var gone = removed.ToHashSet();
        Assert.Equal(before.Where(a => !gone.Contains(a.GroupMemberId)).ToList(), after);
        Assert.DoesNotContain(after, a => gone.Contains(a.GroupMemberId));
    }

    /// <summary>
    /// Calls the Trip-side handler directly in a fresh DI scope. IGSContext is never set there, no GS nor deletion filter applied
    /// </summary>
    private async Task RunMembersRemovedHandlerAsync(Guid groupId, params Guid[] memberIds)
    {
        await using var scope = App.Services.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<IIntegrationEventHandler<GroupMembersRemoved>>();
        await handler.HandleAsync(new GroupMembersRemoved(Guid.CreateVersion7(), DateTime.UtcNow, groupId, memberIds), CancellationToken.None);
    }

    // ───────────── Business flow (through PATCH) ─────────────
    //"FullyQualifiedName~Remove_member_clears_their_assignments_in_every_trip"
    [Fact]
    public async Task Remove_member_clears_their_assignments_in_every_trip()
    {
        var w = await SeedWorld4DeleteAsync();
        var ann = MemberOfName(w.Members, "Ann");
        var before = await AssignmentsAsync(w.GroupId);
        Assert.Equal(w.Tour.TripIds.Count, before.Count(a => a.GroupMemberId == ann.Id));   // seed: Ann is in every trip

        var res = await PatchGroupAsync(await ClientOfAsync(w.Users["owner"]), w.GroupId, CastChangeSet(deleted: [ann.Id]));

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        AssertOnlyAssignmentsOfRemoved(before, await AssignmentsAsync(w.GroupId), ann.Id);
        Assert.Equal(SeededRows with { Assignments = SeededRows.Assignments - w.Tour.TripIds.Count },
        await App.TourRowsAsync(w.GroupId));                                   // tour, trips, rooms untouched
    }

    //"FullyQualifiedName~Remove_several_members_in_one_patch_clears_all_of_their_assignments"
    [Fact]
    public async Task Remove_several_members_in_one_patch_clears_all_of_their_assignments()
    {
        var w = await SeedWorld4DeleteAsync();
        var (ann, par) = (MemberOfName(w.Members, "Ann"), MemberOfName(w.Members, "Par"));
        var before = await AssignmentsAsync(w.GroupId);

        var res = await PatchGroupAsync(await ClientOfAsync(w.Users["owner"]), w.GroupId, CastChangeSet(deleted: [ann.Id, par.Id]));

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        AssertOnlyAssignmentsOfRemoved(before, await AssignmentsAsync(w.GroupId), ann.Id, par.Id);
    }
    //"FullyQualifiedName~Remove_member_keeps_other_groups_assignments"
    [Fact]
    public async Task Remove_member_keeps_other_groups_assignments()
    {
        var a = await SeedWorld4DeleteAsync("a");
        var b = await SeedWorld4DeleteAsync("b");
        var bBefore = await AssignmentsAsync(b.GroupId);

        var res = await PatchGroupAsync(await ClientOfAsync(a.Users["owner"]), a.GroupId,
            CastChangeSet(deleted: [MemberOfName(a.Members, "Ann").Id]));

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.Equal(bBefore, await AssignmentsAsync(b.GroupId));
    }

    //"FullyQualifiedName~Mixed_change_set_clears_only_the_deleted_member"
    [Fact]
    public async Task Mixed_change_set_clears_only_the_deleted_member()
    {
        var w = await SeedWorld4DeleteAsync();
        var (ann, pri) = (MemberOfName(w.Members, "Ann"), MemberOfName(w.Members, "Pri"));
        var before = await AssignmentsAsync(w.GroupId);

        var res = await PatchGroupAsync(await ClientOfAsync(w.Users["owner"]), w.GroupId, CastChangeSet(
            added: [NewMemberByName("Neo")],
            updated: [EditMember(pri, "Pri renamed")],
            deleted: [ann.Id]));

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        AssertOnlyAssignmentsOfRemoved(before, await AssignmentsAsync(w.GroupId), ann.Id);   // rename and add touch no assignment
    }

    //"FullyQualifiedName~Update_without_deletions_keeps_every_assignment"
    [Fact]
    public async Task Update_without_deletions_keeps_every_assignment()
    {
        var w = await SeedWorld4DeleteAsync();
        var before = await AssignmentsAsync(w.GroupId);

        var res = await PatchGroupAsync(await ClientOfAsync(w.Users["owner"]), w.GroupId,
            CastChangeSet(updated: [EditMember(MemberOfName(w.Members, "Ann"), "Ann renamed")]));

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.Equal(before, await AssignmentsAsync(w.GroupId));
    }

    //"FullyQualifiedName~Remove_member_without_assignments_keeps_every_assignment"
    [Fact]
    public async Task Remove_member_without_assignments_keeps_every_assignment()
    {
        var w = await SeedWorld4DeleteAsync();
        var owner = await ClientOfAsync(w.Users["owner"]);
        Assert.Equal(HttpStatusCode.NoContent, (await PatchGroupAsync(owner, w.GroupId, CastChangeSet(added: [NewMemberByName("Neo")]))).StatusCode);
        var neo = MemberOfName(await MembersInDbAsync(w.GroupId), "Neo");
        var before = await AssignmentsAsync(w.GroupId);

        var res = await PatchGroupAsync(owner, w.GroupId, CastChangeSet(deleted: [neo.Id]));

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.Equal(before, await AssignmentsAsync(w.GroupId));
    }

    // ───────────── Rejected removals publish nothing ─────────────
    //"FullyQualifiedName~Rejected_removal_keeps_every_assignment"
    [Theory]
    [InlineData("primary removes a member he didn't add", HttpStatusCode.Forbidden)]
    [InlineData("owner removes the owner row",            HttpStatusCode.Forbidden)]
    [InlineData("valid removal + forbidden removal",      HttpStatusCode.Forbidden)]
    [InlineData("valid removal + invalid new name",       HttpStatusCode.BadRequest)]
    public async Task Rejected_removal_keeps_every_assignment(string scen, HttpStatusCode expected)
    {
        var w = await SeedWorld4DeleteAsync();
        var ann = MemberOfName(w.Members, "Ann");
        var ownerRow = w.Members.Single(m => m.UserId == w.Users["owner"].Id);
        var before = await AssignmentsAsync(w.GroupId);

        var (actor, cs) = scen switch
        {
            "primary removes a member he didn't add" => ("primary", CastChangeSet(deleted: [ann.Id])),
            "owner removes the owner row"            => ("owner",   CastChangeSet(deleted: [ownerRow.Id])),
            "valid removal + forbidden removal"      => ("owner",   CastChangeSet(deleted: [ann.Id, ownerRow.Id])),
            "valid removal + invalid new name"       => ("owner",   CastChangeSet(added: [NewMemberByName("")], deleted: [ann.Id])),
            _ => throw new ArgumentOutOfRangeException(nameof(scen)),
        };


        var res = await PatchGroupAsync(await ClientOfAsync(w.Users[actor]), w.GroupId, cs);
        Assert.Equal(expected, res.StatusCode);
        Assert.Equal(before, await AssignmentsAsync(w.GroupId));
        Assert.Equal(w.Members, await MembersInDbAsync(w.GroupId));
    }

    //"FullyQualifiedName~Removing_an_already_removed_member_is_rejected_and_changes_nothing"
    [Fact]
    public async Task Removing_an_already_removed_member_is_rejected_and_changes_nothing()
    {
        var w = await SeedWorld4DeleteAsync();
        var owner = await ClientOfAsync(w.Users["owner"]);
        var ann = MemberOfName(w.Members, "Ann");
        Assert.Equal(HttpStatusCode.NoContent, (await PatchGroupAsync(owner, w.GroupId, CastChangeSet(deleted: [ann.Id]))).StatusCode);
        var before = await AssignmentsAsync(w.GroupId);

        var res = await PatchGroupAsync(owner, w.GroupId, CastChangeSet(deleted: [ann.Id]));

        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);                              // removed id = id that doesn't exist
        Assert.Equal(before, await AssignmentsAsync(w.GroupId));
    }

    //"FullyQualifiedName~Removed_users_can_be_linked_to_the_group_again"
    [Fact]
    public async Task Removed_users_can_be_linked_to_the_group_again()
    {
        // Guards the partial unique index (UserId, GroupId) WHERE DeletedAt IS NULL.
        var w = await SeedWorld4DeleteAsync();
        var owner = await ClientOfAsync(w.Users["owner"]);
        var par = MemberOfName(w.Members, "Par");
        var participant = w.Users["participant"];

        Assert.Equal(HttpStatusCode.NoContent, (await PatchGroupAsync(owner, w.GroupId, CastChangeSet(deleted: [par.Id]))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await PatchGroupAsync(owner, w.GroupId, CastChangeSet(added: [NewMemberByName("Par again")]))).StatusCode);
        var again = MemberOfName(await MembersInDbAsync(w.GroupId), "Par again");

        await LinkAsync(again.Id, participant.Id, AppMemberRole.PARTICIPANT);               // throws on a unique-index violation

        Assert.Equal(participant.Id, MemberOfName(await MembersInDbAsync(w.GroupId), "Par again").UserId);
    }

    // ───────────── Handler called directly (no HTTP, no group scope) ─────────────

    //"FullyQualifiedName~Handler_without_group_scope_removes_only_listed_members"
    [Fact]
    public async Task Handler_without_group_scope_removes_only_listed_members()
    {
        var w = await SeedWorld4DeleteAsync();
        var ann = MemberOfName(w.Members, "Ann");
        var before = await AssignmentsAsync(w.GroupId);

        await RunMembersRemovedHandlerAsync(w.GroupId, ann.Id);

        AssertOnlyAssignmentsOfRemoved(before, await AssignmentsAsync(w.GroupId), ann.Id);
    }

    //"FullyQualifiedName~Handler_run_twice_is_harmless"
    [Fact]
    public async Task Handler_run_twice_is_harmless()
    {
        var w = await SeedWorld4DeleteAsync();
        var ann = MemberOfName(w.Members, "Ann");
        var before = await AssignmentsAsync(w.GroupId);

        await RunMembersRemovedHandlerAsync(w.GroupId, ann.Id);
        await RunMembersRemovedHandlerAsync(w.GroupId, ann.Id);                              // duplicate delivery later

        AssertOnlyAssignmentsOfRemoved(before, await AssignmentsAsync(w.GroupId), ann.Id);
    }
    //"FullyQualifiedName~Handler_with_no_member_ids_changes_nothing"
    [Fact]
    public async Task Handler_with_no_member_ids_changes_nothing()
    {
        var w = await SeedWorld4DeleteAsync();
        var before = await AssignmentsAsync(w.GroupId);

        await RunMembersRemovedHandlerAsync(w.GroupId);

        Assert.Equal(before, await AssignmentsAsync(w.GroupId));
    }

    //"FullyQualifiedName~Handler_ignores_member_ids_of_another_group"
    [Fact]
    public async Task Handler_ignores_member_ids_of_another_group()
    {
        var a = await SeedWorld4DeleteAsync("a");
        var b = await SeedWorld4DeleteAsync("b");
        var bAnn = MemberOfName(b.Members, "Ann");
        var aBefore = await AssignmentsAsync(a.GroupId);
        var bBefore = await AssignmentsAsync(b.GroupId);

        await RunMembersRemovedHandlerAsync(a.GroupId, bAnn.Id);                              // event for group A, id from group B

        Assert.Equal(aBefore, await AssignmentsAsync(a.GroupId));
        Assert.Equal(bBefore, await AssignmentsAsync(b.GroupId));                             // the GroupId condition protects B
    }


    // ───────────── Race (looped: timing differs per run) ─────────────
    //"FullyQualifiedName~Concurrent_removal_of_the_same_member_succeeds_once"
    [Fact]
    public async Task Concurrent_removal_of_the_same_member_succeeds_once()
    {
        var owner = await App.CreateUserAsync("owner@mail.com", role: AppMemberRole.PRIMARY, tier: UserTier.ULTRA);

        for (var round = 0; round < RaceRounds; round++)
        {
            var client = await ClientOfAsync(owner);                                         // tokens live 6 s in tests
            var groupId = await CreateGroupAsync(client, "Ann", "Bob", "Carl");
            var members = await MembersInDbAsync(groupId);
            await App.SeedTourAsync(groupId, owner.Id, [.. members.Select(m => m.Id)]);
            var ann = MemberOfName(members, "Ann");
            var bob = MemberOfName(members, "Bob");
            var before = await AssignmentsAsync(groupId);

            var codes = await ApiHelper.FireTogetherAsync(
                () => PatchGroupAsync(client, groupId, CastChangeSet(deleted: [ann.Id])),
                () => PatchGroupAsync(client, groupId, CastChangeSet(deleted: [ann.Id])),
                () => PatchGroupAsync(client, groupId, CastChangeSet(deleted: [bob.Id])),
                () => PatchGroupAsync(client, groupId, CastChangeSet(deleted: [bob.Id]))
            );


            Array.Sort(codes);
            Assert.True(codes.SequenceEqual([HttpStatusCode.NoContent, HttpStatusCode.NoContent, HttpStatusCode.Forbidden,  HttpStatusCode.Forbidden]),
                $"round {round}: got {string.Join(", ", codes.Select(c => (int)c))}");
            AssertOnlyAssignmentsOfRemoved(before, await AssignmentsAsync(groupId), ann.Id, bob.Id);
        }
    }

//"FullyQualifiedName~Client_abort_after_commit_still_clears_assignments"
[Fact(Skip = "Only run when Group edit handler delay 2s after group update commited")]
public async Task Client_abort_after_commit_still_clears_assignments()
{
    var w = await SeedWorld4DeleteAsync();
    var ann = MemberOfName(w.Members, "Ann");
    var owner = await ClientOfAsync(w.Users["owner"]);
    var before = await AssignmentsAsync(w.GroupId);

    // Cancel at 1 s: after the commit (fast), inside the 2 s delay, before the publish
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
    //throw 1s after send
    await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
        owner.PatchAsJsonAsync($"/api/Group/{w.GroupId}",
            new GroupWriteDto(CastChangeSet(deleted: [ann.Id]), "Group", Desc), cts.Token));


    // Make sure the cancel landed after the commit; otherwise this run proves nothing
    var annRow = (await MemberStampsAsync(App.ConnectionString, w.GroupId)).Single(m => m.Id == ann.Id);
    Assert.True(annRow.DeletedAt is not null, "cancel landed before the commit: raise the delay or cancel later");

    // The server keeps running after the client leaves: wait for the delay + publish to finish
    var deadline = DateTime.UtcNow.AddSeconds(5);
    List<Assignment> after;
    do
    {
        await Task.Delay(200);
        after = await AssignmentsAsync(w.GroupId);
    } while (after.Any(a => a.GroupMemberId == ann.Id) && DateTime.UtcNow < deadline);

    AssertOnlyAssignmentsOfRemoved(before, after, ann.Id);
}
}
