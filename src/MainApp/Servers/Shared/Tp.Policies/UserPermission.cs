using System.Text.Json.Serialization;

namespace Tp.Policies;

public enum GroupActorRole
{
    Owner, Primary, Participant
}
[JsonConverter(typeof(JsonStringEnumConverter<AppMemberRole>))]
public enum AppMemberRole
{
    PRIMARY=1, PARTICIPANT=0
}
public record Actor(GroupActorRole Role, int UserId);
public record MemberTarget(Guid Id, AppMemberRole Role, int CreatedBy, bool IsOwner);

public static class GroupPermission
{
    public static bool CanEditGroup(Actor a) => a.Role is GroupActorRole.Primary || a.Role is GroupActorRole.Owner;
    public static bool CanDeleteGroup(Actor a) => a.Role is GroupActorRole.Owner;
    public static bool CanWriteTour(Actor a) => a.Role is GroupActorRole.Owner || a.Role is GroupActorRole.Primary;
    public static bool CanAddMember(Actor a, AppMemberRole r) => a.Role is GroupActorRole.Owner || (a.Role is GroupActorRole.Primary && r is AppMemberRole.PARTICIPANT);
    public static bool CanChangeRole(Actor a, MemberTarget t) => a.Role is GroupActorRole.Owner && !t.IsOwner;
    public static bool CanChangeName(Actor a , MemberTarget t) => IsOwnParticipant(a,t);
    public static bool CanDeleteMember(Actor a, MemberTarget t) => IsOwnParticipant(a,t) && !t.IsOwner;
    private static bool IsOwnParticipant(Actor a, MemberTarget t) => a.Role is GroupActorRole.Owner || (a.Role is GroupActorRole.Primary && t.CreatedBy == a.UserId && t.Role is AppMemberRole.PARTICIPANT );
}

