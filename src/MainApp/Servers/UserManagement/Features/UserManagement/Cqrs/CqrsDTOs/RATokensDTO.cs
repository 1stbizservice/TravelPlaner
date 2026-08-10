namespace Tp.UserManagement.Cqrs.DTOs;
public record RATokensDto(string Access, string Refresh, string DeviceId, DateTime? PersistentTime);