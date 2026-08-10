using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Models.Base;

namespace UserManagement.Models.App;

public class AppUser : IdentityUser<int>, IAuditable
{
    public DateTime CreatedAt {get;set;}
    public int CreatedBy {get;set;}
    public DateTime ModifiedAt {get;set;}
    public int ModifiedBy {get;set;}
    public string DisplayName {get;set;} = string.Empty;
    public AppUserStatus Status {get;set;}
    public UserTier Tier {get;set;}
    public DateTime? RevokedAt {get;set;}

}
public enum AppUserStatus
{
    PENDING, ACTIVE, SUSPENDED, DELETED
}

public class AppUserEntityConfig : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.Property(x=>x.Status).HasDefaultValue(AppUserStatus.PENDING);
    }
}