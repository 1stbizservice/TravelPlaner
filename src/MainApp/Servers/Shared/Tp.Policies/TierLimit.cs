

using Tp.GlobalExceptionHandler;

namespace Tp.Policies;

public enum UserTier {BASIC, PRO, ULTRA}
public static class TierLimit
{

    public static readonly IReadOnlyDictionary<AppEntity, int> AppEntitiesLimit = new  Dictionary<AppEntity, int>
    {
        {AppEntity.Group, 100},
        {AppEntity.GroupMember, 1000},
        {AppEntity.Tour, 1},
        {AppEntity.Trip, 20},
        {AppEntity.Room, 1000},

    }.AsReadOnly();

    public static readonly IReadOnlyDictionary<AppEntity, int> AppEntitiesLimitBasic = new  Dictionary<AppEntity, int>
    {
        {AppEntity.Group, 5},
        {AppEntity.GroupMember, 10},
        {AppEntity.Tour, 1},
        {AppEntity.Trip, 5},
        {AppEntity.Room, 5},

    }.AsReadOnly();

    public static readonly IReadOnlyDictionary<AppEntity, int> AppEntitiesLimitPro = new  Dictionary<AppEntity, int>
    {
        {AppEntity.Group, 50},
        {AppEntity.GroupMember, 100},
        {AppEntity.Tour, 1},
        {AppEntity.Trip, 20},
        {AppEntity.Room, 50},

    }.AsReadOnly();

    public static readonly IReadOnlyDictionary<AppEntity, int> AppEntitiesLimitUltra = AppEntitiesLimit;

    public static IReadOnlyDictionary<AppEntity, int> GetTierLimit(UserTier tier)
    {
        return tier switch
        {
            UserTier.PRO => AppEntitiesLimitPro,
            UserTier.ULTRA => AppEntitiesLimitUltra,
            UserTier.BASIC => AppEntitiesLimitBasic,
        };
    }
    public static int GetTierLimitByEntity(UserTier tier, AppEntity entity)
    {
        return GetTierLimit(tier)[entity];
    }
    public static void  EnsureWithInLimit(UserTier tier, AppEntity entity, int current, int added, int deleted)
    {
        if (added == 0) return;
        var limit = GetTierLimitByEntity(tier, entity);
        if (current + added - deleted > limit) throw new TierLimitedException(tier, entity);

    }

}


public class TierLimitedException(UserTier tier, AppEntity entity) : ForbiddenException(
    $" {tier} User reached max {entity} limit ({TierLimit.GetTierLimitByEntity(tier, entity)}", "TIER_LIMIT_REACHED", entity.ToString()
)
{
    public AppEntity AtEntity => entity;

}