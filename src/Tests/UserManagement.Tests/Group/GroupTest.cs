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
    public async Task Create_entities_under_user_tier_limit_satisfy_system_boundaries(UserTier tier, bool isExceed  = false)
    {
        await using var db = App.NewDbScope();
        var user = await App.CreateUserAsync($"{tier}@mail.com", role: AppMemberRole.PRIMARY, tier: tier);
        var (client, _) = await App.AuthenticatedClientAsync(user);

        var maxGroups = AppBoundaries.GetTierLimitByEntity(tier, AppEntities.Group) + Convert.ToInt32(isExceed) ;
        var maxMembers = AppBoundaries.GetTierLimitByEntity(tier, AppEntities.GroupMember) + Convert.ToInt32(isExceed) ;
        var maxTours = AppBoundaries.GetTierLimitByEntity(tier, AppEntities.Tour) + Convert.ToInt32(isExceed) ;
        var maxTrips = AppBoundaries.GetTierLimitByEntity(tier, AppEntities.Trip) + Convert.ToInt32(isExceed) ;
        var maxRooms = AppBoundaries.GetTierLimitByEntity(tier, AppEntities.Room) + Convert.ToInt32(isExceed) ;


        await foreach(var resG in PostAsyc(client,$"/api/Group", maxGroups, (count)=> new GroupCreateDto($"Group {count} [{tier}]", "")))
        {
            var dataG = await resG.Content.ReadFromJsonAsync<GroupReadDto>();
            await AssertResourceCreated(resG, dataG, isExceed);

            await foreach(var resM in PostAsyc(client,  $"/api/Group/${dataG!.Id}",  maxMembers, (count)=> new GroupMemberCreateDto(
                    $"Member {count} of Group {dataG.Id}"
                    , count == 1 ? AppMemberRole.PRIMARY : AppMemberRole.PARTICIPANT
                    , "")
            )) {
                var dataM = await resM.Content.ReadFromJsonAsync<GroupMemberReadDto>();
                await AssertResourceCreated(resG, dataM, isExceed);
            }

            await foreach(var resT in PostAsyc(client,$"/api/Tour/${dataG.Id}", 1, (count)=> new TourCreateDto(
                    $"Tour {count} of Group {dataG.Id}", TourStatus.Planning
                )
            )) {
                var dataT = await resT.Content.ReadFromJsonAsync<TourReadDto>();
                await AssertResourceCreated(resT, dataT, isExceed);

                var date0 = new DateOnly(2026, 11, 10);
                await foreach(var resP in PostAsyc(client,$"/api/Tour/${dataG.Id}/${dataT!.Id}", maxTrips, (count)=> new TripCreateDto(
                        $"Trip {count} of Tour {dataT.Id}", date0, date0.AddDays(1)
                    )
                )) {
                    date0 = date0.AddDays(2);
                    var dataP = await resP.Content.ReadFromJsonAsync<TripReadDto>();
                    await AssertResourceCreated(resP, dataP, isExceed);


                    await foreach(var resR in PostAsyc(client,$"/api/Tour/${dataG.Id}/${dataT.Id}/${dataP!.Id}", maxRooms, (count)=> new RoomCreateDto($"Room {count} of Trip {dataP!.Id}", [])
                    ))
                    {
                    var dataR = await resR.Content.ReadFromJsonAsync<RoomReadDto>();
                    await AssertResourceCreated(resR, dataR, isExceed);
                    }
                }

            }

        }

    }

    private async IAsyncEnumerable<HttpResponseMessage> PostAsyc<TPayload>(HttpClient client, string url, int count, Func<int, TPayload> createPayload)
    {
         foreach(int i in Enumerable.Range(1,count + 1 ))
        {
            var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create<TPayload>(createPayload(i))
            };
            var res = await client.SendAsync(req);
            yield return res;

        }
    }

    private async Task AssertResourceCreated(HttpResponseMessage res, Object? data, bool isExceed)
    {
        var expectingCode = isExceed ? HttpStatusCode.Forbidden : HttpStatusCode.Created;
        Assert.Equal(expectingCode, res.StatusCode);
        Assert.NotNull(data);
    }


}