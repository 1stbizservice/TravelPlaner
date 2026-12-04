
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tp.Policies;
using Tp.EF.AuditingConfig;
using Tp.GroupManagement.GroupScoped;
using Tp.UserManagement.Models.App;
using Tp.EF.SoftDeleteConfig;


namespace Tp.GroupManagement.Models.Group;
public class AppGroupMember: IAuditable, ISoftDeleteable
{
    public Guid Id {get;set;}
    public int? UserId {get;set;}
    public string Name {get;set;} = string.Empty;
    public string InvitedEmail {get;set;} = string.Empty;
    public bool IsConfirmed {get => this.UserId is not null;}
    public AppMemberRole GroupRole {get;set;} = AppMemberRole.PARTICIPANT;
    public AppGroup Group {get;set;}
    public Guid GroupId {get;set;}

     public DateTime CreatedAt {get;set;}
    public int CreatedBy {get;set;}
    public DateTime ModifiedAt {get;set;}
    public int ModifiedBy {get;set;}

    public DateTime? DeletedAt { get; set; } = null;
    public Guid? DeletionId { get; set; } = null;

}
