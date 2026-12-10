using System.Linq.Expressions;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.Cqrs.Common.Queries;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.Dto;
using Tp.Policies;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.UserManagement.Models.App;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.GroupManagement;


[Collection(ApiCollection.Name)]
[Trait("Category", "GroupWriteTest")]
public class GroupWriteTest(TestFactory factory) : DbTestBase(factory)
{
    private const string Desc = "Description";
    private sealed record GroupMemberRow(Guid Id, Guid GroupId, string Name, AppMemberRole Role, int? UserId, string Email);
    private record World(Guid GroupId, List<GroupMemberRow> Members, GroupMemberRow OwnerMember, Dictionary<string, HttpClient> Clients);
    private static GroupMemberRow MemberOfName(IEnumerable<GroupMemberRow> Members, string Name) => Members.Single(m=> m.Name == Name);
    private static GroupMemberWriteDto EditMember(GroupMemberRow Member, string? Name=null, AppMemberRole? Role = null, string? Email = null ) => new(Member.Id, Name ?? Member.Name, Role ?? Member.Role, Email ?? Member.Email);
    private static GroupMemberWriteDto NewMemberByName(string Name) => new(Guid.NewGuid(), Name, AppMemberRole.PARTICIPANT, null);
    private static ChangeSet<GroupMemberWriteDto> CastChangeSet(GroupMemberWriteDto[]? added = null, GroupMemberWriteDto[]? updated = null, Guid[]? deleted = null)
        => new(added ?? [], updated ?? [], deleted ?? []);
    private static Task<HttpResponseMessage> PostGroupAsync(HttpClient client, ChangeSet<GroupMemberWriteDto> cs,
        string? name = "Group", string? desc = Desc)
        => client.PostAsJsonAsync("/api/Group", new GroupWriteDto(cs, name, desc));
    private static Task<HttpResponseMessage> PatchGroupAsync(HttpClient client, Guid groupId, ChangeSet<GroupMemberWriteDto> cs,
        string? name = "Group", string? desc = Desc)
        => client.PatchAsJsonAsync($"/api/Group/{groupId}", new GroupWriteDto(cs, name, desc));

    private static Task<HttpResponseMessage> DeleteGroupAsync(HttpClient client, Guid groupId )
        => client.DeleteAsync($"/api/Group/{groupId}");


     /// <summary>Reads members from a NEW scope, so we see the database, not EF's change tracker.</summary>
    private async Task<List<GroupMemberRow>> MembersInDbAsync(Guid groupId)
    {
        await using var db = App.NewDbScope();
        var members = await db.GroupDb.Members.AsNoTracking()
            .Where(m => m.GroupId == groupId).OrderBy(m => m.Name).ToListAsync();
        return [.. members.Select(m => new GroupMemberRow(m.Id, m.GroupId,  m.Name, m.GroupRole, m.UserId, m.InvitedEmail))];
    }
    private async Task<int> GroupsOwnedInDbAsync(int ownerId)
    {
        await using var db = App.NewDbScope();
        return await db.GroupDb.Groups.CountAsync(g => g.OwnerId == ownerId);
    }
    private async Task<GroupReadDto> GroupInDbAsync(Guid groupId)
    {
        await using var db =  App.NewDbScope();
        return await db.GroupDb.Groups.Where(g=> g.Id == groupId).AsNoTracking().Select(g=> new GroupReadDto(g.Id, g.Name, g.Description, g.Members.Count(), g.CreatedAt)).FirstAsync();
    }
     /// <summary>Owner (DisplayName "Test user") creates a group through the API with the given member names.</summary>
    private async Task<(AppUser owner, HttpClient client, Guid groupId, List<GroupMemberRow> members)> OwnerWithGroupAsync(
        string[] names, UserTier tier = UserTier.BASIC, string email = "owner@mail.com")
    {
        var owner = await App.CreateUserAsync(email, role: AppMemberRole.PRIMARY, tier: tier);
        var (client, _) = await App.AuthenticatedClientAsync(owner);
        var res = await PostGroupAsync(client, CastChangeSet(added: [.. names.Select(n => NewMemberByName(n))]));
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var data = await res.Content.ReadFromJsonAsync<CreatedDto>();
        Assert.NotEqual(Guid.Empty, data!.Id);
        return (owner, client, data.Id, await MembersInDbAsync(data.Id));
    }

    /// <summary>Simulates "a user accepted the invite": links a member row to a user and sets its role.</summary>
    private async Task LinkAsync(Guid memberId, int? userId, AppMemberRole role)
    {
        await using var db = App.NewDbScope();
        await db.GroupDb.Members.Where(m => m.Id == memberId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.UserId, userId).SetProperty(m => m.GroupRole, role));
    }
    private static async Task AssertTierLimitAsync(HttpResponseMessage res)
    {
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
        var error = await res.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(error);


        var ct = error.Extensions["Errors"].ToString();
        var appErrors = JsonSerializer.Deserialize<AppError[]>(ct,  JsonSerializerOptions.Web);


        Assert.NotNull(appErrors);

        Assert.Contains("TIER_LIMIT_REACHED", appErrors.Select(e=> e.Code));

    }

    /// <summary>
    /// One group with every role situation:
    /// Pri = PRIMARY linked to `primary`, Par = PARTICIPANT linked to `participant`,
    /// OPar = participant added by the owner, OPri = PRIMARY added by the owner (no user),
    /// PriPar = participant added by `primary` (CreatedBy = primary).
    /// </summary>
    private async Task<World> PermissionWorldAsync()
    {
        var (owner, client, groupId, members) = await OwnerWithGroupAsync(["Pri", "Par", "OPar", "OPri"]);
        var primary = await App.CreateUserAsync("primary@mail.com", role: AppMemberRole.PRIMARY);
        var participant = await App.CreateUserAsync("participant@mail.com", role: AppMemberRole.PARTICIPANT);
        await LinkAsync(MemberOfName(members, "Pri").Id, primary.Id, AppMemberRole.PRIMARY);
        await LinkAsync(MemberOfName(members, "Par").Id, participant.Id, AppMemberRole.PARTICIPANT);
        await LinkAsync(MemberOfName(members, "OPri").Id, null, AppMemberRole.PRIMARY);

        var (primaryClient, _) = await App.AuthenticatedClientAsync(primary);
        var res = await PatchGroupAsync(primaryClient, groupId, CastChangeSet(added: [NewMemberByName("PriPar")]));
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);

        var (participantClient, _) = await App.AuthenticatedClientAsync(participant);
        members = await MembersInDbAsync(groupId);
        return new World(groupId, members, members.Single(m=> m.UserId == owner.Id), new()
        {
            ["owner"] = client, ["primary"] = primaryClient, ["participant"] = participantClient
        });
        //Create

    }

    [Fact]
    public async Task Create_group_not_reuse_client_ids()
    {
        var owner = await App.CreateUserAsync("owner@mail.com", role: AppMemberRole.PRIMARY);
        var (client, _) = await App.AuthenticatedClientAsync(owner);
        var clientId = Guid.NewGuid();
        GroupMemberWriteDto[] added = [NewMemberByName("Ann") with { Id = clientId }, NewMemberByName("Bob")];
        var res = await PostGroupAsync(client, CastChangeSet(added: added));
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var data = await res.Content.ReadFromJsonAsync<CreatedDto>();
        Assert.NotNull(data);
        var members = await MembersInDbAsync(data.Id);
        Assert.Equal(3, members.Count);
        Assert.DoesNotContain(members, r => r.Id == clientId || r.Id == Guid.Empty);
        Assert.Contains(members, r => r.UserId == owner.Id && r.Role == AppMemberRole.PRIMARY);
    }
    [Fact]
    public async Task Create_empty_group_succeeds()
    {
        var user = await App.CreateUserAsync("plain@mail.com");   // app role PARTICIPANT
        var (client, _) = await App.AuthenticatedClientAsync(user);

        var res = await PostGroupAsync(client, CastChangeSet());

        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
    }
    [Theory]
    [InlineData("blank")]       // empty after trim
    [InlineData("dup-case")]    // "ann" vs "Ann"
    [InlineData("dup-trim")]    // " Ann " vs "Ann"
    [InlineData("dup-owner")]   // "TEST USER" vs owner's row "Test user"
    [InlineData("too-long")]    // 41 chars
    [InlineData("updated")]     // Create must not carry Updated
    [InlineData("deleted")]     // Create must not carry Deleted
    public async Task Create_with_invalid_members_returns_400_and_creates_nothing(string Scen)
    {
        var owner = await App.CreateUserAsync("owner@mail.com", role: AppMemberRole.PRIMARY);
        var (client, _) = await App.AuthenticatedClientAsync(owner);
        var cs = Scen switch
        {

            "dup-case" => CastChangeSet(added: [NewMemberByName("Ann"), NewMemberByName("ann")]),
            "dup-trim" => CastChangeSet(added: [NewMemberByName("Ann"), NewMemberByName(" Ann ")]),
            "dup-owner" => CastChangeSet(added: [NewMemberByName("Ann"), NewMemberByName("TEST USER")]),
            "too-long" =>  CastChangeSet(added: [NewMemberByName(new string('x', AppLimit.UserNameLimit + 1))]),
            "updated" => CastChangeSet(updated: [NewMemberByName("Ann") with {Id = Guid.NewGuid()}]),
            "deleted" => CastChangeSet(deleted: [Guid.NewGuid()]),
            _ => CastChangeSet(added: [NewMemberByName("Ann"), NewMemberByName("   ")]),
        };
        var res = await PostGroupAsync(client, cs);
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var groupCount = await GroupsOwnedInDbAsync(owner.Id);
        Assert.Equal(0, groupCount);
    }

    [Theory]
    [InlineData(UserTier.BASIC, 4,   true)]
    [InlineData(UserTier.BASIC, 5,   false)]
    [InlineData(UserTier.BASIC, 7,   false)]   // downgraded user still over the limit
    [InlineData(UserTier.PRO,   49,  true)]
    [InlineData(UserTier.PRO,   50,  false)]
    [InlineData(UserTier.ULTRA, 99,  true)]
    [InlineData(UserTier.ULTRA, 100, false)]
    public async Task Create_satisfy_group_limit(UserTier tier, int alreadyOwned, bool ok)
    {
        var owner = await App.CreateUserAsync("owner@mail.com", role: AppMemberRole.PRIMARY, tier: tier);
        for (var i = 0; i < alreadyOwned; i++) await App.CreateAndInsertGroupAsync(owner);
        var (client, _) = await App.AuthenticatedClientAsync(owner);
        var res = await PostGroupAsync(client, CastChangeSet());
        if (ok) Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        else await AssertTierLimitAsync(res);

        var groupCount = await GroupsOwnedInDbAsync(owner.Id);
        Assert.Equal(alreadyOwned + (ok ? 1 : 0),groupCount);

    }
    [Theory]
    [InlineData(UserTier.BASIC, 9,    true)]    // owner + 9 = 10
    [InlineData(UserTier.BASIC, 10,   false)]
    [InlineData(UserTier.PRO,   99,   true)]
    [InlineData(UserTier.PRO,   100,  false)]
    [InlineData(UserTier.ULTRA, 999,  true)]
    [InlineData(UserTier.ULTRA, 1000, false)]
    public async Task Create_satisfy_group_member_limit(UserTier tier, int limit, bool ok)
    {
        var owner = await App.CreateUserAsync("owner@mail.com", role: AppMemberRole.PRIMARY, tier: tier);
        var (client, _) = await App.AuthenticatedClientAsync(owner);

        var members = Enumerable.Range(1, limit).Select(i=> NewMemberByName($"Member {i}"));
        var res = await PostGroupAsync(client, CastChangeSet(added: [..members]));
        if (ok)
        {
            Assert.Equal(HttpStatusCode.Created, res.StatusCode);
            var data = await res.Content.ReadFromJsonAsync<CreatedDto>();
            Assert.NotNull(data);
            var memberCount = await MembersInDbAsync(data.Id);
            Assert.Equal(limit+1, memberCount.Count);
            return;
        }
        await AssertTierLimitAsync(res);
        var groupCount = await GroupsOwnedInDbAsync(owner.Id);
        Assert.Equal(0, groupCount);
    }

    // ─────────────────────── Create + Update: group fields ───────────────────────

    [Theory]
    [InlineData(true,  "name-empty")]
    [InlineData(true,  "name-long")]
    [InlineData(true,  "desc-empty")]
    [InlineData(true,  "desc-long")]
    [InlineData(true,  "name-null")]
    [InlineData(true,  "desc-null")]
    [InlineData(false, "name-empty")]
    [InlineData(false, "name-long")]
    [InlineData(false, "desc-empty")]
    [InlineData(false, "desc-long")]
    public async Task Update_invalid_group_fields_returns_400_and_writes_nothing(bool isCreate, string field)
    {
         var (name, desc) = field switch
        {
            "name-null"  => (null, Desc),
            "desc-null"  => ("Group", null),
            "name-empty" => ("", Desc),
            "name-long"  => (new string('n', AppLimit.GroupNameLimit + 1), Desc),
            "desc-empty" => ("Group", ""),
            _            => ("Group", new string('d', AppLimit.GroupDescriptionLimit + 1)),
        };
        if (isCreate)
        {
            var owner = await App.CreateUserAsync("owner@mail.com", role: AppMemberRole.PRIMARY);
            var (client, _) = await App.AuthenticatedClientAsync(owner);
            var res = await PostGroupAsync(client, CastChangeSet(), name, desc);
            Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
            var groupCount = await GroupsOwnedInDbAsync(owner.Id);
            Assert.Equal(0, groupCount);
        } else
        {
            var (owner, client, groupId, members) = await OwnerWithGroupAsync(["Ann "]);
            var res = await PatchGroupAsync(client, groupId, CastChangeSet(), name, desc);
            Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
            await using var db = App.NewDbScope();
            var group = await db.GroupDb.Groups.AsNoTracking().SingleAsync(g => g.Id == groupId);
            Assert.Equal(("Group", Desc), (group.Name, group.Description));

        }
    }
    [Theory]
    [InlineData("name-null")]
    [InlineData("desc-null")]
    [InlineData("email-null")]
    public async Task Update_null_group_fields_not_overwrite_existing(string field)
    {
        var owner = await App.CreateUserAsync("owner@mail.com", role: AppMemberRole.PRIMARY);
        var (client, _) = await App.AuthenticatedClientAsync(owner);
        var res = await PostGroupAsync(client, CastChangeSet(), "Group", Desc);
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var groupCount = await GroupsOwnedInDbAsync(owner.Id);
        Assert.Equal(1, groupCount);
        var data = await res.Content.ReadFromJsonAsync<CreatedDto>();
        Assert.NotNull(data);
        var groupId = data.Id;
        const string defaultEmail = "default@mail.com";
        string? name = "Group Edit";
        string? desc = "Description Edit";
        string? email = defaultEmail;
        switch (field)
        {
            case "name-null":
                name = null;
                break;
            case "desc-null":
                desc = null;
                break;
            case "email-null":
                email = null;
                break;
        }

        res = await PatchGroupAsync(client, groupId, CastChangeSet([NewMemberByName("Ann") with {Email = defaultEmail}, NewMemberByName("Bob")]), name, desc);
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        var group = await GroupInDbAsync(groupId);
        var members = await MembersInDbAsync(groupId);
        res =  await PatchGroupAsync(client, groupId, CastChangeSet(updated: [EditMember(MemberOfName(members, "Ann"), Email: email), EditMember(MemberOfName(members, "Bob"), Email: defaultEmail)]), null, null);
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        members = await MembersInDbAsync(groupId);
        var ann = MemberOfName(members, "Ann");
        var bob = MemberOfName(members, "Bob");
        Assert.Equal(defaultEmail, bob.Email);
        switch (field)
        {
            case "name-null":
                Assert.Equal("Group", group.Name);
                Assert.Equal(desc, group.Description);
                Assert.Equal(email, ann.Email);
                break;
            case "desc-null":
                Assert.Equal(name, group.Name);
                Assert.Equal(Desc, group.Description);
                Assert.Equal(email, ann.Email);
                break;
            case "email-null":
                Assert.Equal(name, group.Name);
                Assert.Equal(desc, group.Description);
                Assert.Equal(defaultEmail, ann.Email);
                break;
        }



    }

    [Fact]
    public async Task User_without_name_still_can_create_and_update_group()
    {
        var user = await App.CreateUserAsync(name: "", email: (new string('x', 50) ) + "@mail.com");
        var (client,_) = await App.AuthenticatedClientAsync(user);
        var res = await PostGroupAsync(client, CastChangeSet(added: [NewMemberByName("Test member")]));
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var data =  await res.Content.ReadFromJsonAsync<CreatedDto>();
        Assert.NotNull(data);
        var members = await MembersInDbAsync(data.Id);
        var userMember = members.Single(m=> m.UserId == user.Id);
        Assert.Equal(user.Email?.Split('@')[0][..AppLimit.UserNameLimit], userMember.Name);
    }

    [Theory]
    [InlineData("deleted-twice")]
    [InlineData("updated-twice")]
    [InlineData("updated-and-deleted")]
    public async Task Update_with_repeated_ids_returns_400_and_writes_nothing(string Scen)
    {
        var (owner, client, groupId, members) = await OwnerWithGroupAsync(["Ann", "Bob"]);
        var ann = MemberOfName(members, "Ann");
        var cs = Scen switch
        {
            "deleted-twice" => CastChangeSet(added: [NewMemberByName("X")], deleted: [ann.Id, ann.Id]),
            "updated-twice" => CastChangeSet(updated: [EditMember(ann, "A1"), EditMember(ann, "A2")]),
            _               => CastChangeSet(updated: [EditMember(ann, "A1")], deleted: [ann.Id]),
        };
        var res = await PatchGroupAsync(client, groupId, cs);
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var memberCount = await MembersInDbAsync(groupId);
        Assert.Equal(members, await MembersInDbAsync(groupId));
    }

    [Theory]
    [InlineData("foreign-delete")]
    [InlineData("foreign-update")]
    [InlineData("unknown-delete")]
    public async Task Update_with_member_id_outside_group_returns_403_and_writes_nothing(string Scen)
    {
        var (_, _, strangeId, strangeMembers) = await OwnerWithGroupAsync(["Strange"], email: "strange@mail.com");
        var (owner, client, groupId, members) = await OwnerWithGroupAsync(["Ann"]);
        var stranger = MemberOfName(strangeMembers, "Strange");
        var cs = Scen switch
        {
            "foreign-delete" => CastChangeSet(deleted: [stranger.Id]),
            "foreign-update" => CastChangeSet(updated: [EditMember(stranger, "Hacked")]),
            _                => CastChangeSet(deleted: [Guid.NewGuid()]),
        };
        var res = await PatchGroupAsync(client, groupId, cs);
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
        Assert.Equal(strangeMembers, await MembersInDbAsync(strangeId));
        Assert.Equal(members, await MembersInDbAsync(groupId));
    }
    [Fact]
    public async Task Update_adds_members_with_server_ids()
    {
        var (_, client, groupId, rows) = await OwnerWithGroupAsync(["Ann"]);

        var res = await PatchGroupAsync(client, groupId, CastChangeSet(added: [NewMemberByName("X") with {Id = Guid.Empty}, NewMemberByName("Y") with {Id = Guid.Empty}]));   // both Guid.Empty

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        var after = await MembersInDbAsync(groupId);
        Assert.Equal(rows.Count + 2, after.Count);
        Assert.DoesNotContain(after, r => r.Id == Guid.Empty);
    }

    // ─────────────────────── Update: names on the final list ───────────────────────
    [Theory]
    [InlineData("rename", "ann")]         // rename duplicate, ignoring case
    [InlineData("rename", "TEST USER")]   // duplicate of the owner's row
    [InlineData("rename", "   ")]         // blank
    [InlineData("add",    "BOB")]         // add duplicate, ignoring case
    [InlineData("add",    " Ann ")]       // duplicate after trim
    [InlineData("add",    "too-long")]
    public async Task Update_with_invalid_final_names_returns_400_and_writes_nothing(string op, string name)
    {
        var (_, client, groupId, members) = await OwnerWithGroupAsync(["Ann", "Bob"]);
        if (name == "too-long") name = new string('x', AppLimit.UserNameLimit + 1);
        var res = await PatchGroupAsync(client, groupId,
            op == "rename" ? CastChangeSet(updated: [EditMember(MemberOfName(members, "Bob"), name)]) : CastChangeSet(added: [NewMemberByName(name)]));
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Equal(members, await MembersInDbAsync(groupId));
    }
    [Theory]
    [InlineData(true)]    // rename Ann -> "Bob" while Bob is deleted
    [InlineData(false)]   // swap Ann <-> Bob
    public async Task Update_valid_name_moves_succeed(bool deleteBob)
    {
        var (_, client, groupId, members) = await OwnerWithGroupAsync(["Ann", "Bob"]);
        var (ann, bob) = (MemberOfName(members, "Ann"), MemberOfName(members, "Bob"));
        var cs = deleteBob
            ? CastChangeSet(updated: [EditMember(ann, "Bob")], deleted: [bob.Id])
            : CastChangeSet(updated: [EditMember(ann, "Bob"), EditMember(bob, "Ann")]);

        var res = await PatchGroupAsync(client, groupId, cs);

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        var names = (await MembersInDbAsync(groupId)).ToDictionary(r => r.Id, r => r.Name);
        Assert.Equal("Bob", names[ann.Id]);
        if (deleteBob) Assert.False(names.ContainsKey(bob.Id));
        else Assert.Equal("Ann", names[bob.Id]);
    }
    // ───────────────────────────── Update: limits ─────────────────────────────
    [Theory]
    [InlineData(9,  false, 1, 1, true)]    // at BASIC limit (owner + 9): add 1 + delete 1
    [InlineData(9,  false, 1, 0, false)]   // at limit: add 1
    [InlineData(11, true,  1, 1, false)]   // PRO group downgraded to BASIC with 12: adds blocked
    [InlineData(11, true,  0, 1, true)]    // ...deleting still works
    public async Task Update_member_limit_uses_final_count(int limit, bool downgrade, int add, int delete, bool ok)
    {
        var names = Enumerable.Range(1, limit).Select(i => $"Member{i}").ToArray();
        var (_, client, groupId, members) = await OwnerWithGroupAsync(names, tier: downgrade ? UserTier.PRO : UserTier.BASIC);
        if (downgrade)
        {
            await using var db = App.NewDbScope();
            await db.GroupDb.Groups.Where(g => g.Id == groupId)
                .ExecuteUpdateAsync(s => s.SetProperty(g => g.Tier, UserTier.BASIC));
        }
        var res = await PatchGroupAsync(client, groupId, CastChangeSet(
            added:   [.. Enumerable.Range(1, add).Select(i => NewMemberByName($"X{i}"))],
            deleted: [.. members.Where(r => r.UserId is null).Take(delete).Select(r => r.Id)]));
        if (ok) Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        else await AssertTierLimitAsync(res);
        Assert.Equal(ok ? members.Count + add - delete : members.Count, (await MembersInDbAsync(groupId)).Count);

    }
    [Fact]
    public async Task Update_by_basic_primary_uses_pro_owner_tier()
    {
        var (_, _, groupId, members) = await OwnerWithGroupAsync(["Pri"], tier: UserTier.PRO);
        var primary = await App.CreateUserAsync("primary@mail.com", role: AppMemberRole.PRIMARY);   // BASIC
        await LinkAsync(MemberOfName(members, "Pri").Id, primary.Id, AppMemberRole.PRIMARY);
        var (client, _) = await App.AuthenticatedClientAsync(primary);

        var res = await PatchGroupAsync(client, groupId, CastChangeSet(added: [.. Enumerable.Range(1, 10).Select(i => NewMemberByName($"X{i}"))]));

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);   // 12 members: over BASIC (10), under PRO (100)
        Assert.Equal(12, (await MembersInDbAsync(groupId)).Count);
    }

    // ──────────────────── Update: roles, owner protection, all-or-nothing ────────────────────

    [Theory]
    [InlineData("participant", "rename",  "OPar", HttpStatusCode.Forbidden)]   // PARTICIPANT is read-only
    [InlineData("participant", "add",     "-",         HttpStatusCode.Forbidden)]
    [InlineData("primary",     "add",     "-",         HttpStatusCode.NoContent)]
    [InlineData("primary",     "add-pri", "-",         HttpStatusCode.Forbidden)]   // PRIMARY can't add a PRIMARY
    [InlineData("primary",     "rename",  "PriPar",   HttpStatusCode.NoContent)]   // own participant
    [InlineData("primary",     "delete",  "PriPar",   HttpStatusCode.NoContent)]
    [InlineData("primary",     "rename",  "OPar", HttpStatusCode.Forbidden)]   // not added by them
    [InlineData("primary",     "delete",  "OPar", HttpStatusCode.Forbidden)]
    [InlineData("primary",     "delete",  "OPri",      HttpStatusCode.Forbidden)]
    [InlineData("primary",     "promote", "PriPar",   HttpStatusCode.Forbidden)]   // roles are owner-only
    [InlineData("primary",     "rename",  "owner",     HttpStatusCode.Forbidden)]
    [InlineData("owner",       "rename",  "PriPar",   HttpStatusCode.NoContent)]   // owner edits anyone
    [InlineData("owner",       "rename",  "owner",     HttpStatusCode.NoContent)]
    [InlineData("owner",       "promote", "OPar", HttpStatusCode.NoContent)]
    [InlineData("owner",       "promote", "Par",       HttpStatusCode.NoContent)]   // linked member, email unchanged
    [InlineData("owner",       "demote",  "OPri",      HttpStatusCode.NoContent)]
    [InlineData("owner",       "delete",  "Pri",       HttpStatusCode.NoContent)]
    [InlineData("owner",       "add-pri", "-",         HttpStatusCode.NoContent)]
    [InlineData("owner",       "delete",  "owner",     HttpStatusCode.Forbidden)]   // owner row protected
    [InlineData("owner",       "demote",  "owner",     HttpStatusCode.Forbidden)]
    [InlineData("primary",      "change-mail",  "OPar",     HttpStatusCode.Forbidden)]
    public async Task Update_member_permissions_match_role_rules(string actor, string op, string target, HttpStatusCode expected)
    {
        var world = await PermissionWorldAsync();
        var beUpdated = target switch
        {
            "owner" => world.OwnerMember,
            "-" => null,
            _ => MemberOfName(world.Members, target)
        };
        var cs = op switch
        {
            "rename"  => CastChangeSet(updated: [EditMember(beUpdated!, beUpdated!.Name + "2")]),
            "promote" => CastChangeSet(updated: [EditMember(beUpdated!, Role: AppMemberRole.PRIMARY)]),
            "demote"  => CastChangeSet(updated: [EditMember(beUpdated!, Role: AppMemberRole.PARTICIPANT)]),
            "delete"  => CastChangeSet(deleted: [beUpdated!.Id]),
            "add-pri" => CastChangeSet(added: [NewMemberByName("NewOne") with {Role = AppMemberRole.PRIMARY}]),
            "change-mail" => CastChangeSet(updated: [EditMember(beUpdated!, Email: "newMail@mail.com")]),
            _         => CastChangeSet(added: [NewMemberByName("NewOne")]),
        };
        var res = await PatchGroupAsync(world.Clients[actor], world.GroupId, cs);
        Assert.Equal(expected, res.StatusCode);
        var members = await MembersInDbAsync(world.GroupId);

        if (expected != HttpStatusCode.NoContent)
        {
            Assert.Equal(world.Members, members);   // all-or-nothing
            return;
        }

        var member = beUpdated is null ? null : members.SingleOrDefault(m=> m.Id == beUpdated.Id);
        switch(op)
        {
            case "delete":  Assert.Null(member); break;
            case "rename":  Assert.Equal(beUpdated!.Name + "2", member!.Name); break;
            case "promote": Assert.Equal(AppMemberRole.PRIMARY, member!.Role); break;
            case "demote":  Assert.Equal(AppMemberRole.PARTICIPANT, member!.Role); break;
            default:        Assert.Equal(world.Members.Count + 1, members.Count); break;
        }

    }
    [Fact]
    public async Task Update_valid_change_plus_forbidden_change_writes_nothing()
    {
        var (owner, client, groupId, members) = await OwnerWithGroupAsync(["Ann"]);
        var ownerMember = members.Single(r => r.UserId == owner.Id);

        var res = await PatchGroupAsync(client, groupId,
            CastChangeSet(added: [NewMemberByName("New")], updated: [EditMember(MemberOfName(members, "Ann"), "Ann2")], deleted: [ownerMember.Id]),
            name: "Renamed group");

        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
        Assert.Equal(members, await MembersInDbAsync(groupId));
        await using var db = App.NewDbScope();
        Assert.Equal("Group", (await db.GroupDb.Groups.AsNoTracking().SingleAsync(g => g.Id == groupId)).Name);

    }

    [Theory]
    [InlineData("Par",       HttpStatusCode.Forbidden)]   // linked to a user: email locked
    [InlineData("OPar", HttpStatusCode.NoContent)]   // still an invite: email editable
    public async Task Update_member_email_editable_only_before_linking(string target, HttpStatusCode expected)
    {
        var world = await PermissionWorldAsync();
        var beUpdated = MemberOfName(world.Members, target);

        var res = await PatchGroupAsync(world.Clients["owner"], world.GroupId, CastChangeSet(updated: [EditMember(beUpdated) with { Email = "new@mail.com" }]));

        Assert.Equal(expected, res.StatusCode);
        var after = MemberOfName(await MembersInDbAsync(world.GroupId), target);
        Assert.Equal(expected == HttpStatusCode.NoContent ? "new@mail.com" : beUpdated.Email, after.Email);
    }

    [Fact]
    public async Task Create_in_parallel_at_limit_minus_one_only_one_succeeds()
    {
        var user = await App.CreateUserAsync();
        var (client, _) = await App.AuthenticatedClientAsync(user);
        foreach(var i in Enumerable.Range(0, 4))
        {
            var res = await PostGroupAsync(client, CastChangeSet());
            Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        }
        Assert.Equal(4, await GroupsOwnedInDbAsync(user.Id));
        var results = await Task.WhenAll(Enumerable.Range(0, 4).Select( i => PostGroupAsync(client, CastChangeSet())));
        Assert.Single(results, (res)=> res.StatusCode == HttpStatusCode.Created);
        Assert.All(results.Where(res=> res.StatusCode != HttpStatusCode.Created), (res) => Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode) );

        Assert.Equal(5, await GroupsOwnedInDbAsync(user.Id));
    }

    [Fact]
    public async Task Update_in_parallel_at_limit_minus_one_only_one_succeeds()
    {
        var (user, client, groupId, members) = await OwnerWithGroupAsync([.. Enumerable.Range(1, 8).Select(i=> $"Member {i}")]);


        var results = await Task.WhenAll(Enumerable.Range(1, 5).Select( i => PatchGroupAsync(client, groupId, CastChangeSet(added: [NewMemberByName($"Member Exceed {i}")]), "Edit group", "Edit desc")));
        Assert.Single(results, r => r.StatusCode == HttpStatusCode.NoContent);
        await Assert.AllAsync(results.Where(r=> r.StatusCode != HttpStatusCode.NoContent), async r =>
        {
            await AssertTierLimitAsync(r);
        });
        Assert.Equal(10, (await MembersInDbAsync(groupId)).Count);

    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden)]
    public async Task Update_by_non_member_is_rejected_and_writes_nothing(HttpStatusCode expected)
    {
        var (_, _, groupId, members) = await OwnerWithGroupAsync(["Ann"]);
        var outsider = await App.CreateUserAsync("outsider@mail.com", role: AppMemberRole.PRIMARY);
        var (client, _) = await App.AuthenticatedClientAsync(outsider);

        var res = await PatchGroupAsync(client, groupId, CastChangeSet(added: [NewMemberByName("Intruder")]), "Hacked", null);

        Assert.Equal(expected, res.StatusCode);
        Assert.Equal(members, await MembersInDbAsync(groupId));
        Assert.Equal("Group", (await GroupInDbAsync(groupId)).Name);
    }

    [Fact]
    public async Task Owner_saves_mixed_change_set_and_reload_shows_exactly_that()
    {
        //The owner renames the group, adds 2,
        // renames 1, promotes 1 and removes 1 in one save → reloading shows exactly that.
        var (owner, client, groupId, members) = await OwnerWithGroupAsync(["Ann", "Bob", "Carl"]);
        var cs = CastChangeSet(
                added: [NewMemberByName("Dan"), NewMemberByName("Eve")],
                updated: [
                    EditMember(MemberOfName(members, "Ann"), Name: "Annie"),
                    EditMember(MemberOfName(members, "Carl"), Role: AppMemberRole.PRIMARY),
                ],
                deleted: [MemberOfName(members, "Bob").Id]
            );
        var res = await PatchGroupAsync(client, groupId, cs, "Renamed", "New Description");
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);

        var group = await client.GetFromJsonAsync<GroupReadDto>($"/api/Group/{groupId}");
        Assert.Equal(("Renamed", "New Description", 5), (group!.Name, group.Description, group.TotalMembers));

        var page = await client.GetFromJsonAsync<PageResultDto<GroupMemberReadDto>>(
        $"/api/Group/{groupId}/Members?PageNumber=1&PageSize=50");

        var others = page!.Payload.Where(m => m.UserId != owner.Id)
                              .OrderBy(m => m.Name).Select(m => (m.Name, m.Role)).ToList();
        Assert.Equal<(string, AppMemberRole)>([
            ("Annie", AppMemberRole.PARTICIPANT),
            ("Carl", AppMemberRole.PRIMARY),
            ("Dan", AppMemberRole.PARTICIPANT),
            ("Eve", AppMemberRole.PARTICIPANT)
        ], others);
        var ann = MemberOfName(members, "Ann");
        var bob = MemberOfName(members, "Bob");
        Assert.Contains(page.Payload, m => m.Id == ann.Id && m.Name == "Annie");
        Assert.DoesNotContain(page.Payload, m => m.Id == bob.Id);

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

        var tourPage = await client.GetFromJsonAsync<PageResultDto<GroupMemberReadDto>>(
            $"/api/Group/{groupId}/Members?PageNumber=1&PageSize=50"
        );
        Assert.NotNull(tourPage);
    Assert.Empty(tourPage.Payload);



    }
}