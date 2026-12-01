using System.Numerics;
using System.Text.Json.Serialization;

namespace Tp.Contracts;
public enum UserTier {BASIC, PRO, ULTRA}
public enum AppUserStatus
{
    PENDING, ACTIVE, SUSPENDED, DELETED
}
[JsonConverter(typeof(JsonStringEnumConverter<AppMemberRole>))]
public enum AppMemberRole
{
    PRIMARY=1, PARTICIPANT=0
}

public enum AppEntity
    {
        Group, GroupMember, Tour, Trip, Room
    }
public static class AppLockKey
{
    public const int GroupOwner = 1001;
    public static FormattableString GetXactLockQuery(int key1, int key2) => $"SELECT pg_advisory_xact_lock({key1}, {key2})";
}
public static class AppBoundaries
{
    public const int UserNameLimit = 40;
    public const int GroupNameLimit = 100;
    public const int GroupDescriptionLimit = 500;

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
            _ => AppEntitiesLimitBasic,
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
        Console.WriteLine($"Current: {current}, Lim: {limit}, Add: {added}, Type: {entity}");

        if (entity == AppEntity.GroupMember && current == 0) limit -=1;
        if (current + added - deleted > limit) throw new TierLimitedException(tier, entity);

    }

}
