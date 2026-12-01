
using Tp.Contracts;

namespace Tp.GroupManagement.Dto;

public record GroupReadDto(Guid Id, string Name, string Description, int TotalMembers, DateTime CreatedAt);

public record GroupWriteDto( ChangeSet<GroupMemberWriteDto> Members, string? Name, string? Description );


public record GroupReadStatDto(int GroupsCount, int MembersCount, DateTime? LatestCreation);

