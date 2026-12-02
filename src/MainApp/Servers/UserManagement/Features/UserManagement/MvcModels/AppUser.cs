using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tp.Policies;
using Tp.EF.AuditingConfig;
using Tp.Contracts;

namespace Tp.UserManagement.Models.App;

public class AppUser : IdentityUser<int>, IAuditable
{
    public DateTime CreatedAt {get;set;}
    public int CreatedBy {get;set;}
    public DateTime ModifiedAt {get;set;}
    public int ModifiedBy {get;set;}
    [Required]
    [MaxLength(SystemLimit.UserNameLimit, ErrorMessage = $"Exceed display name limit")]
    public string DisplayName {get;set;} = string.Empty;
    public AppUserStatus Status {get;set;}
    public UserTier Tier {get;set;}
    public DateTime? RevokedAt {get;set;}

    public AppUser Update(string? DisplayName = null, UserTier? Tier = null, AppUserStatus? Status = null)
    {
        this.DisplayName = DisplayName ?? this.DisplayName;
        this.Tier = Tier ?? this.Tier;
        this.Status = Status ?? this.Status;
        return this;
    }
}


public class AppUserEntityConfig : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.Property(x=>x.Status).HasDefaultValue(AppUserStatus.PENDING);
        builder.Property(x=>x.DisplayName).HasMaxLength(SystemLimit.UserNameLimit);
    }
}