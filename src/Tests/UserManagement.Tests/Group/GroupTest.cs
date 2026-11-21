using System.Collections;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tp.Contracts;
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
    [Fact]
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
    [Theory]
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
        await foreach(var resG in PostMultiAsync(client, $"/api/Group", maxGroups + + Convert.ToInt32(isExceed), (i)=>
        {
            return new GroupWriteDto($"Group {i}", $"Group {i} of user {user.Email} tier {tier}", membersSet);
        }))
        {
            groupCount+=1;
            var data = await resG.Content.ReadFromJsonAsync<CreatedDto>();
            await AssertResourceCreated(resG, data, groupCount > maxGroups);
        }


    }

    [Theory]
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

        var resM = await PostSingleAsync(client, $"/api/Group", (_)=>
        {
            return new GroupWriteDto($"New group", $"Group of user {user.Email} tier {tier}", membersSet);

        });
        var data = await resM.Content.ReadFromJsonAsync<CreatedDto>();
        await AssertResourceCreated(resM, data, membersSet.Added.Count + 1 > maxMembers);

    }


    private async IAsyncEnumerable<HttpResponseMessage> PostMultiAsync<TPayload>(HttpClient client, string url, int count, Func<int, TPayload> createPayload)
    {
         foreach(int i in Enumerable.Range(1,count ))
        {

            yield return await PostSingleAsync(client, url, createPayload, i);

        }
    }
    private async Task<HttpResponseMessage> PostSingleAsync<TPayload>(HttpClient client, string url,  Func<int, TPayload> createPayload, int index =1 )
    {
        var req = new HttpRequestMessage(HttpMethod.Post, url)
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


}