namespace Tp.UserManagement.Cqrs.DTOs;

public record StringPoliciesDto(bool RequireDigit, bool RequireUpperCase, bool RequireLowerCase, bool RequireNonAlphanumeric,
int MinLength,  int MaxLength, int UniqueChars);