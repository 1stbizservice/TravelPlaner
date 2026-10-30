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