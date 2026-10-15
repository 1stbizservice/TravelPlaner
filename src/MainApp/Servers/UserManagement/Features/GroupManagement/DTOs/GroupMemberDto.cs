using Tp.Contracts.Group;

namespace Tp.GroupManagement.Dto;

public record GroupMemberDto(Guid Id, Guid GroupId, string Name, AppMemberRole Role, int? UserId);

public record UserGroupMemberDto(Guid Id, Guid GroupId, string Name, AppMemberRole Role, bool IsOwner);


