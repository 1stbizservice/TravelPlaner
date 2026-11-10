
namespace Tp.GroupManagement.Dto;

public record GroupReadDto(Guid Id, string Name, string Description, int TotalMembers, DateTime CreatedAt);
public record GroupCreateDto(string Name, string Description);

public record GroupReadStatDto(int GroupsCount, int MembersCount, DateTime? LatestCreation);

