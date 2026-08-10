namespace UserManagement.DTOs.Internal;
public record StringPolicyResult(bool RequireDigit, bool RequireUpperCase, bool RequireLowerCase, bool RequireNonAlphanumeric,
int MinLength,  int MaxLength, int UniqueChars);