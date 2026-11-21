using Tp.Contracts;

namespace Tp.GroupManagement.Dto;

public record GroupMemberReadDto(Guid Id, Guid GroupId, string Name, AppMemberRole Role, int? UserId);

public record GroupMemberWriteDto(Guid Id, string Name, AppMemberRole Role, string Email);


public record UserGroupMemberDto(Guid Id, Guid GroupId, string Name, AppMemberRole Role, bool IsOwner);


