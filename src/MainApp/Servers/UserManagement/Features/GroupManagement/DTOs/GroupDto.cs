using Tp.Contracts.Group;

namespace Tp.GroupManagement.Dto;

public record GroupDto(Guid Id, string Name, string Description, int TotalMembers, DateTime CreatedAt);

public record GroupStatDto(int GroupsCount, int MembersCount, DateTime LatestCreation);

