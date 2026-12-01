
using Tp.Contracts;

namespace Tp.GroupManagement.Dto;

public record GroupReadDto(Guid Id, string Name, string Description, int TotalMembers, DateTime CreatedAt);

public record GroupWriteDto( ChangeSet<GroupMemberWriteDto> Members, string? Name = null, string? Description = null );


public record GroupReadStatDto(int GroupsCount, int MembersCount, DateTime? LatestCreation);

