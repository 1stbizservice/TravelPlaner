using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tp.UserManagement.Models.App;
public enum RevokedReason {LOGOUT, ROTATE, REUSE}
public enum DeviceType {BROWSER, MOBILE}
public class RefreshToken
{
    public int Id {get;set;}
    public string Token {get;set;} = string.Empty;
    public int UserId {get;set;}
    public required AppUser User {get;set;}
    public DateTime CreatedAt {get;set;}
    public DateTime ExpiresAt {get;set;}
    public DateTime? RevokedAt {get;private set;}
    public RevokedReason? RevokedReason {get; private set;}
    public bool IsPersistent {get;set;}
    public RefreshToken Revoke(RevokedReason reason)
    {
        RevokedReason = reason;
        RevokedAt = DateTime.UtcNow;
        return this;
    }
    public bool IsActive => RevokedAt is null && ExpiresAt >= DateTime.UtcNow;
    public string DeviceId {get;set;} = string.Empty;
    public DeviceType DeviceType {get;set;}
}
public class RefreshTokenConfig : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasIndex(x=>new {x.UserId, x.DeviceId}).HasFilter("\"RevokedAt\" is null");
        builder.ToTable(x=>x.HasCheckConstraint("CK_RefreshToken_Revoke", """ ("RevokedAt" is null) = ("RevokedReason" is null) """));
    }
}