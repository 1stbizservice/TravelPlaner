namespace UserManagement.Models.App;
public class RefreshToken
{
    public int Id {get;set;}
    public string Token {get;set;} = string.Empty;
    public int UserId {get;set;}
    public DateTime CreatedAt {get;set;}
    public DateTime ExpiresAt {get;set;}
    public DateTime? RevokedAt {get;set;}

    public string? ReplacedBy {get;set;}
    public bool IsActive => RevokedAt is null && ExpiresAt >= DateTime.UtcNow;
    public bool IsValid => IsActive && RevokedAt == null && ReplacedBy == null;
    public string DeviceId {get;set;} = string.Empty;
}