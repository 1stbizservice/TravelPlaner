using Tp.Contracts;

namespace Tp.UserManagement.Cqrs.DTOs;

public record UserDto(string DisplayName, string Email, string Password);
public record UserSummaryDto(string DisplayName, string Email);
public record UserDetailDto(UserTier Tier, string DisplayName, string Email, AppUserStatus Status, DateTime CreatedAt): UserSummaryDto(DisplayName, Email);

