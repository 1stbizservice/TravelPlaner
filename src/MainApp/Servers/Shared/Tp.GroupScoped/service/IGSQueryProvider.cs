using Tp.Contracts.Group;

namespace Tp.GroupManagement.GroupScoped;
public interface IGSQueryProvider
{
    public Task<IEnumerable<AppGroupMemberDto>> GetGroupMembers(Guid GroupId, int UserId, CancellationToken ct);
    public Task<IEnumerable<AppGroupDto>> GetGroups(int UserId, CancellationToken ct);

}

public record AppGroupDto(Guid GroupId, int OwnerId, string GroupName, string GroupDescription);
public record AppGroupMemberDto(Guid MemberId, Guid GroupId, int UserId, string MemberName, AppMemberRole GroupRole );
