using Tp.Contracts;

namespace Tp.GroupManagement.GroupScoped;
public interface IGSQueryProvider
{
    public Task<IEnumerable<UserGroupMember>> GetGroupMembers(Guid GroupId, int UserId, CancellationToken ct);
    public Task<IEnumerable<UserGroup>> GetGroups(int UserId, CancellationToken ct);

}

public record UserGroup(Guid GroupId, int OwnerId, string GroupName, string GroupDescription);
public record UserGroupMember(Guid MemberId, Guid GroupId, int UserId, string MemberName, AppMemberRole GroupRole, bool IsOwner );
