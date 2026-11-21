
using Tp.Contracts;

namespace Tp.GroupManagement.Dto;

public record GroupReadDto(Guid Id, string Name, string Description, int TotalMembers, DateTime CreatedAt);

public record GroupWriteDto( string Name, string Description, ChangeSet<GroupMemberWriteDto> Members);


public record GroupReadStatDto(int GroupsCount, int MembersCount, DateTime? LatestCreation);

