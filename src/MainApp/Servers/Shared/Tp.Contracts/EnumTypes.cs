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
public enum AppEntities
    {
        Group, GroupMember, Tour, Trip, Room
    }
public static class AppBoundaries
{

    public static readonly IReadOnlyDictionary<AppEntities, int> AppEntitiesLimit = new  Dictionary<AppEntities, int>
    {
        {AppEntities.Group, 100},
        {AppEntities.GroupMember, 1000},
        {AppEntities.Tour, 100},
        {AppEntities.Trip, 20},
        {AppEntities.Room, 1000},

    }.AsReadOnly();

    public static readonly IReadOnlyDictionary<AppEntities, int> AppEntitiesLimitBasic = new  Dictionary<AppEntities, int>
    {
        {AppEntities.Group, 5},
        {AppEntities.GroupMember, 10},
        {AppEntities.Tour, 5},
        {AppEntities.Trip, 5},
        {AppEntities.Room, 5},

    }.AsReadOnly();

    public static readonly IReadOnlyDictionary<AppEntities, int> AppEntitiesLimitPro = new  Dictionary<AppEntities, int>
    {
        {AppEntities.Group, 50},
        {AppEntities.GroupMember, 100},
        {AppEntities.Tour, 50},
        {AppEntities.Trip, 20},
        {AppEntities.Room, 50},

    }.AsReadOnly();

    public static readonly IReadOnlyDictionary<AppEntities, int> AppEntitiesLimitUltra = AppEntitiesLimit;

    public static IReadOnlyDictionary<AppEntities, int> GetTierLimit(UserTier tier)
    {
        return tier switch
        {
            UserTier.PRO => AppEntitiesLimitPro,
            UserTier.ULTRA => AppEntitiesLimitUltra,
            _ => AppEntitiesLimitBasic,
        };
    }
    public static int GetTierLimitByEntity(UserTier tier, AppEntities entity)
    {
        return GetTierLimit(tier)[entity];
    }
}
