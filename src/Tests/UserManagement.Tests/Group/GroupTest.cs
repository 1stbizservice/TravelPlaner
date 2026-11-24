using System.Collections;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tp.Contracts;
using Tp.Cqrs.Common.Queries;
using Tp.GroupManagement.Dto;
using Tp.GroupManagement.Models.Group;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.TripManagement.Models;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.GroupManagement;

[Collection(ApiCollection.Name)]
[Trait("Category", "GroupTest")]
public class GroupTest(TestFactory app) : DbTestBase(app)
{
    [Fact(Skip = "T")]
    public async Task Insert_2_members_same_user_of_1_group_expect_throw_constraint_err()
    {
        var owner = await App.CreateUserAsync("owner@mail.com");
        var user = await App.CreateUserAsync();
        var member1 = new AppGroupMember() { UserId = user.Id};
        var member2 = new AppGroupMember() { UserId = user.Id};

        var exp = await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
             var group = await App.CreateAndInsertGroupAsync(owner, member1, member2);
        });
        var pg = Assert.IsType<PostgresException>(exp.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, pg.SqlState);
        Assert.Equal("IX_Members_UserId_GroupId", pg.ConstraintName);

    }
    [Theory(Skip = "T")]
    [InlineData(UserTier.BASIC)]
    [InlineData(UserTier.BASIC,    true)]
    [InlineData(UserTier.PRO)]
    [InlineData(UserTier.PRO,      true)]
    [InlineData(UserTier.ULTRA)]
    [InlineData(UserTier.ULTRA,    true)]
    public async Task Create_group_under_user_tier_limit_satisfy_Group_boundaries(UserTier tier, bool isExceed  = false)
    {
        await using var db = App.NewDbScope();
        var user = await App.CreateUserAsync($"{tier}@mail.com", role: AppMemberRole.PRIMARY, tier: tier);
        var (client, _) = await App.AuthenticatedClientAsync(user);

        var maxGroups = AppBoundaries.GetTierLimitByEntity(tier, AppEntity.Group);

        //Act-1, gen many groups to limit
        var groupCount = 0;
        var membersSet = new ChangeSet<GroupMemberWriteDto>([], [], []);
        await foreach(var resG in SendMultiAsync(client, $"/api/Group", maxGroups + + Convert.ToInt32(isExceed), (i)=>
        {
            return new GroupWriteDto($"Group {i}", $"Group {i} of user {user.Email} tier {tier}", membersSet);
        }))
        {
            groupCount+=1;
            var data = await resG.Content.ReadFromJsonAsync<CreatedDto>();
            await AssertResourceCreated(resG, data, groupCount > maxGroups);
        }


    }

    [Theory(Skip = "T")]
    [InlineData(UserTier.BASIC)]
    [InlineData(UserTier.BASIC,    true)]
    [InlineData(UserTier.PRO)]
    [InlineData(UserTier.PRO,      true)]
    [InlineData(UserTier.ULTRA)]
    [InlineData(UserTier.ULTRA,    true)]
    public async Task Create_group_under_user_tier_limit_satisfy_GroupMember_boundaries(UserTier tier, bool isExceed  = false)
    {
        await using var db = App.NewDbScope();
        var user = await App.CreateUserAsync($"{tier}@mail.com", role: AppMemberRole.PRIMARY, tier: tier);
        var (client, _) = await App.AuthenticatedClientAsync(user);

        var maxMembers = AppBoundaries.GetTierLimitByEntity(tier, AppEntity.GroupMember);
        var members = Enumerable.Range(1, maxMembers + Convert.ToInt32(isExceed) - 1).Select(c=> new GroupMemberWriteDto(Guid.NewGuid(), $"Member {c} ", AppMemberRole.PARTICIPANT, "" )).ToList();
        var membersSet = new ChangeSet<GroupMemberWriteDto>(members, [], []);

        var resM = await SendSingleAsync(client, $"/api/Group", (_)=>
        {
            return new GroupWriteDto($"New group", $"Group of user {user.Email} tier {tier}", membersSet);

        });
        var data = await resM.Content.ReadFromJsonAsync<CreatedDto>();
        await AssertResourceCreated(resM, data, membersSet.Added.Count + 1 > maxMembers);



    }

    [Theory(Skip = "T")]
    [InlineData(UserTier.BASIC)]
    [InlineData(UserTier.BASIC,    true)]
    [InlineData(UserTier.PRO)]
    [InlineData(UserTier.PRO,      true)]
    [InlineData(UserTier.ULTRA)]
    [InlineData(UserTier.ULTRA,    true)]
    public async Task Update_group_under_user_tier_limit_satisfy_Group_boundaries(UserTier tier, bool isExceed = false)
    {
        await using var db = App.NewDbScope();
        var owner = await App.CreateUserAsync($"{tier}@mail.com", role: AppMemberRole.PRIMARY, tier: tier);
        var (client, _) = await App.AuthenticatedClientAsync(owner);
        var maxMembers = AppBoundaries.GetTierLimitByEntity(tier, AppEntity.GroupMember);
        var membersSet = new ChangeSet<GroupMemberWriteDto>([], [], []);

        var resG = await SendSingleAsync(client, $"/api/Group", (_)=>
        {
            return new GroupWriteDto($"New group", $"Group of user {owner.Email} tier {tier}", membersSet);

        });
        var data = await resG.Content.ReadFromJsonAsync<CreatedDto>();
        await AssertResourceCreated(resG, data, false);
        var members = Enumerable.Range(1, maxMembers + Convert.ToInt32(isExceed) - 1).Select(c=> new GroupMemberWriteDto(Guid.NewGuid(), $"Member {c} ", AppMemberRole.PARTICIPANT, "" )).ToList();
        membersSet = new ChangeSet<GroupMemberWriteDto>(members, [], []);

        var resM = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_) =>
        {
            return new GroupWriteDto($"New group", $"Group of user {owner.Email} tier {tier}", membersSet);
        }, 1, false);

        await AssertResourceUpdated(resM,membersSet.Added.Count + 1 > maxMembers);

    }

    [Fact]
    public async Task Update_group_satify_GroupMember_permissions()
    {
        await using var db = App.NewDbScope();
        var owner = await App.CreateUserAsync("owner@mail.com", role: AppMemberRole.PRIMARY);
        var primary = await App.CreateUserAsync("primary@mail.com", role: AppMemberRole.PRIMARY);
        var participant = await App.CreateUserAsync("participant@mail.com", role: AppMemberRole.PARTICIPANT);
        var (client, _) = await App.AuthenticatedClientAsync(owner);

        var primaryMember = new GroupMemberWriteDto(Guid.NewGuid(), "Primary 1", AppMemberRole.PRIMARY, "primary@mail.com");
        var participantMember1 = new GroupMemberWriteDto(Guid.NewGuid(), "Participant 1", AppMemberRole.PARTICIPANT, "participant@mail.com");
        var primaryAnother =   new GroupMemberWriteDto(Guid.NewGuid(), "Primary 2", AppMemberRole.PRIMARY, "");
        var participantMember2 =  new GroupMemberWriteDto(Guid.NewGuid(), "Participant 2", AppMemberRole.PARTICIPANT, "");
        var members = new Dictionary<Guid, GroupMemberWriteDto>
        {
            [primaryMember.Id] = primaryMember,
            [primaryAnother.Id] = primaryAnother,
            [participantMember1.Id] = participantMember1,
            [participantMember2.Id] = participantMember2


        };

        var resG = await SendSingleAsync(client, $"/api/Group", (_)=> new GroupWriteDto("Group 1", "", new ChangeSet<GroupMemberWriteDto>([.. members.Values], [], [])));
        var data = await resG.Content.ReadFromJsonAsync<CreatedDto>();
        await AssertResourceCreated(resG, data, false);

        var updated = await db.GroupDb.Members.Where(m=> m.Id == primaryMember.Id).ExecuteUpdateAsync(m=> m.SetProperty(p=> p.UserId, primary.Id));
        Assert.Equal(1, updated);
        updated = await db.GroupDb.Members.Where(m=> m.Id == participantMember1.Id).ExecuteUpdateAsync(m=> m.SetProperty(p=> p.UserId, participant.Id));
        Assert.Equal(1, updated);
        //Act-1, participant cannot edit
        (client, _) = await App.AuthenticatedClientAsync(participant);
        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "", new ChangeSet<GroupMemberWriteDto>([], [], [])), 1, false);
        Assert.Equal(HttpStatusCode.Forbidden, resG.StatusCode);
        var dataStr = await  resG.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("cannot edit group", dataStr?.Extensions?["Errors"]?.ToString());

        //Act-2, primary cannot add another primary
        (client, _) = await App.AuthenticatedClientAsync(primary);
        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "", new ChangeSet<GroupMemberWriteDto>([
            new GroupMemberWriteDto(Guid.NewGuid(), "Another Primary", AppMemberRole.PRIMARY, "")
        ], [], [])), 1, false);
        Assert.Equal(HttpStatusCode.Forbidden, resG.StatusCode);
        dataStr = await  resG.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("cannot add primary", dataStr?.Extensions?["Errors"]?.ToString());

        //Act-2, primary cannot delete another primary
        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "",
            new ChangeSet<GroupMemberWriteDto>([], [], [primaryAnother.Id])), 1, false);
        Assert.Equal(HttpStatusCode.Forbidden, resG.StatusCode);
        dataStr = await  resG.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("cannot delete member", dataStr?.Extensions?["Errors"]?.ToString());

        //Act-3, primary cannot delete participant created by another primary
        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "",
            new ChangeSet<GroupMemberWriteDto>([], [], [participantMember1.Id])), 1, false);
        Assert.Equal(HttpStatusCode.Forbidden, resG.StatusCode);
        dataStr = await  resG.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("cannot delete member", dataStr?.Extensions?["Errors"]?.ToString());

        //Act-3, non-owner primary cannot change role
        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "",
            new ChangeSet<GroupMemberWriteDto>([], [
                new GroupMemberWriteDto(participantMember1.Id, participantMember1.Name, AppMemberRole.PRIMARY, participantMember1.Email)
            ], [])), 1, false);
        Assert.Equal(HttpStatusCode.Forbidden, resG.StatusCode);
        dataStr = await  resG.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("cannot change role", dataStr?.Extensions?["Errors"]?.ToString());

        var memberOfPrimary1 = new GroupMemberWriteDto(Guid.NewGuid(), "Member created by Primary 1", AppMemberRole.PARTICIPANT, "");
        members[memberOfPrimary1.Id] = memberOfPrimary1;
        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "",
            new ChangeSet<GroupMemberWriteDto>([memberOfPrimary1], [], [])), 1, false);
        await AssertResourceUpdated(resG, false);

        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "",
            new ChangeSet<GroupMemberWriteDto>([], [
                new GroupMemberWriteDto(memberOfPrimary1.Id, memberOfPrimary1.Name, AppMemberRole.PRIMARY, memberOfPrimary1.Email)
            ], [])), 1, false);
        Assert.Equal(HttpStatusCode.Forbidden, resG.StatusCode);
        dataStr = await  resG.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("cannot change role", dataStr?.Extensions?["Errors"]?.ToString());


        //Act-4, non-owner primary can change name but cannot change role of their participant
        memberOfPrimary1 = new GroupMemberWriteDto(memberOfPrimary1.Id, memberOfPrimary1.Name + " (edit)", AppMemberRole.PARTICIPANT, memberOfPrimary1.Email);
        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "",
            new ChangeSet<GroupMemberWriteDto>([], [
                memberOfPrimary1
        ], [])), 1, false);
        Assert.Equal(HttpStatusCode.NoContent, resG.StatusCode);
        members[memberOfPrimary1.Id] = memberOfPrimary1;

        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "",
            new ChangeSet<GroupMemberWriteDto>([], [
                new GroupMemberWriteDto(memberOfPrimary1.Id, memberOfPrimary1.Name + " (edit)", AppMemberRole.PRIMARY, memberOfPrimary1.Email)
            ], [])), 1, false);
         Assert.Equal(HttpStatusCode.Forbidden, resG.StatusCode);
        dataStr = await  resG.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("cannot change role", dataStr?.Extensions?["Errors"]?.ToString());

        //Act-5, non-owner primary cannot change name or role of participant from another primary
        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "",
            new ChangeSet<GroupMemberWriteDto>([], [
                new GroupMemberWriteDto(participantMember1.Id, participantMember1.Name + " (edit)", AppMemberRole.PARTICIPANT, participantMember1.Email)
            ], [])), 1, false);
        Assert.Equal(HttpStatusCode.Forbidden, resG.StatusCode);
          dataStr = await  resG.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("cannot change name", dataStr?.Extensions?["Errors"]?.ToString());
        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "",
            new ChangeSet<GroupMemberWriteDto>([], [
                new GroupMemberWriteDto(participantMember1.Id, participantMember1.Name, AppMemberRole.PRIMARY, participantMember1.Email)
            ], [])), 1, false);
        Assert.Equal(HttpStatusCode.Forbidden, resG.StatusCode);
          dataStr = await  resG.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("cannot change role", dataStr?.Extensions?["Errors"]?.ToString());

        //Act-6, owner can change name, role, delete, add member (all roles) and group data of their group;
        (client, _ ) = await App.AuthenticatedClientAsync(owner);
        var participantMember3 = new GroupMemberWriteDto(Guid.NewGuid(), "New participant", AppMemberRole.PARTICIPANT, "");
        var primaryMember3 = new GroupMemberWriteDto(Guid.NewGuid(), "New primary", AppMemberRole.PRIMARY, "");
        members[participantMember3.Id] = participantMember3;
        members[primaryMember3.Id] = primaryMember3;
        members[participantMember1.Id] = new GroupMemberWriteDto(participantMember1.Id, participantMember1.Name + "(edit2)", AppMemberRole.PRIMARY, participantMember1.Email);
        members[memberOfPrimary1.Id] = new GroupMemberWriteDto(memberOfPrimary1.Id, memberOfPrimary1.Name + "(edit2)", AppMemberRole.PRIMARY, memberOfPrimary1.Email);
        members.Remove(primaryMember.Id);
        resG = await SendSingleAsync(client, $"/api/Group/{data!.Id}", (_)=> new GroupWriteDto("Group 1 (edit)", "Group 1 description (edit)",
            new ChangeSet<GroupMemberWriteDto>(
                [
                    participantMember3,
                    primaryMember3,
                ],
                [
                    members[participantMember1.Id],
                    members[memberOfPrimary1.Id]
                ],
                [
                    primaryMember.Id
                ])), 1, false);

        Assert.Equal(HttpStatusCode.NoContent, resG.StatusCode);

        var req = new HttpRequestMessage(HttpMethod.Get, $"/api/Group/{data!.Id}");
        resG = await client.SendAsync(req);
        Assert.Equal(HttpStatusCode.OK, resG.StatusCode);
        var groupData = await resG.Content.ReadFromJsonAsync<GroupReadDto>();
        Assert.NotNull(groupData);
        Assert.Equal("Group 1 (edit)", groupData.Name);
        Assert.Equal("Group 1 description (edit)", groupData.Description);

        req = new HttpRequestMessage(HttpMethod.Get, $"/api/Group/{data!.Id}/Members?PageNumber=1&PageSize=50" );
        resG = await client.SendAsync(req);
        Assert.Equal(HttpStatusCode.OK, resG.StatusCode);
        var membersData = await resG.Content.ReadFromJsonAsync<PageResultDto<GroupMemberReadDto>>();
        Assert.NotNull(membersData);
        var userIdDict = new Dictionary<Guid, int>()
        {
            [primaryMember.Id] = primary.Id,
            [participantMember1.Id] = participant.Id
        };
        var expectedMembers = members.Values.Select(m=> new GroupMemberReadDto(m.Id, data!.Id, m.Name, m.Role,userIdDict.TryGetValue(m.Id, out int userId) ? userId : null ));
         var t = await resG.Content.ReadAsStringAsync();
        Console.WriteLine($"Bugs: {t}");
        Assert.Equivalent(expectedMembers, membersData.Payload);



    }

    private async IAsyncEnumerable<HttpResponseMessage> SendMultiAsync<TPayload>(HttpClient client, string url, int count, Func<int, TPayload> createPayload, bool isPost = true )
    {
         foreach(int i in Enumerable.Range(1,count ))
        {

            yield return await SendSingleAsync(client, url, createPayload, i, isPost);

        }
    }
    private async Task<HttpResponseMessage> SendSingleAsync<TPayload>(HttpClient client, string url,  Func<int, TPayload> createPayload, int index =1, bool isPost = true )
    {
        var req = new HttpRequestMessage(isPost ? HttpMethod.Post : HttpMethod.Patch, url)
        {
            Content = JsonContent.Create<TPayload>(createPayload(index))
        };
        return await client.SendAsync(req);
    }

    private async Task AssertResourceCreated(HttpResponseMessage res, Object? data, bool isExceed)
    {
        var expectingCode = isExceed ? HttpStatusCode.Forbidden : HttpStatusCode.Created;
        Assert.Equal(expectingCode, res.StatusCode);
        Assert.NotNull(data);
    }

    private async Task AssertResourceUpdated(HttpResponseMessage res,  bool isExceed)
    {
        var expectingCode = isExceed ? HttpStatusCode.Forbidden : HttpStatusCode.NoContent;
        Assert.Equal(expectingCode, res.StatusCode);
    }


}