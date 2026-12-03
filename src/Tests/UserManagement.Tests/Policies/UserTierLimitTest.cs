using Tp.Policies;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.Policies;

[Collection(ApiCollection.Name)]
[Trait("Category", "UserTierLimit")]
public class UserTierTest(TestFactory app) : DbTestBase(app)
{
    [Theory]
    [InlineData(UserTier.BASIC, AppEntity.Group, 5)]      [InlineData(UserTier.PRO, AppEntity.Group, 50)]      [InlineData(UserTier.ULTRA, AppEntity.Group, 100)]
    [InlineData(UserTier.BASIC, AppEntity.GroupMember, 10)] [InlineData(UserTier.PRO, AppEntity.GroupMember, 100)] [InlineData(UserTier.ULTRA, AppEntity.GroupMember, 1000)]
    [InlineData(UserTier.BASIC, AppEntity.Tour, 1)]       [InlineData(UserTier.PRO, AppEntity.Tour, 1)]        [InlineData(UserTier.ULTRA, AppEntity.Tour, 1)]
    [InlineData(UserTier.BASIC, AppEntity.Trip, 5)]       [InlineData(UserTier.PRO, AppEntity.Trip, 20)]       [InlineData(UserTier.ULTRA, AppEntity.Trip, 20)]
    [InlineData(UserTier.BASIC, AppEntity.Room, 5)]       [InlineData(UserTier.PRO, AppEntity.Room, 50)]       [InlineData(UserTier.ULTRA, AppEntity.Room, 1000)]
    public void Limit_checker_match_system_policies(UserTier tier, AppEntity entity, int expected)
    {
        Assert.Equal(expected, TierLimit.GetTierLimitByEntity(tier, entity));
    }

    [Theory]
    [InlineData(9,  1, 0, true)]    // reaches the limit
    [InlineData(10, 1, 0, false)]   // one over
    [InlineData(10, 1, 1, true)]    // add 1 + delete 1 at the limit
    [InlineData(10, 2, 1, false)]
    [InlineData(12, 0, 0, true)]    // downgraded: edits only
    [InlineData(12, 0, 5, true)]    // downgraded: deletes only
    [InlineData(12, 1, 2, false)]   // downgraded: final 11, still over
    [InlineData(12, 1, 3, true)]    // downgraded: final 10, back under
    public void EnsureWithInLimit_checks_the_final_count(int current, int added, int deleted, bool ok)
    {
        var exp = Record.Exception(()=>
        {
            TierLimit.EnsureWithInLimit(UserTier.BASIC, AppEntity.GroupMember, current, added, deleted);
        });
        if (ok) Assert.Null(exp);
        else Assert.Equal(AppEntity.GroupMember, Assert.IsType<TierLimitedException>(exp).AtEntity);
    }


}