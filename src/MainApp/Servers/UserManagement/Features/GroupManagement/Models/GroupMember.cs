
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tp.Contracts.Group;
using Tp.GroupManagement.GroupScoped;
using Tp.UserManagement.Models.App;


namespace Tp.GroupManagement.Models.Group;
public class AppGroupMember
{
    public Guid Id {get;set;}
    public int? UserId {get;set;}
    public string Name {get;set;} = string.Empty;
    public string InvitedEmail {get;set;} = string.Empty;
    public bool IsConfirmed {get => this.UserId is not null;}
    public AppMemberRole GroupRole {get;set;} = AppMemberRole.PARTICIPANT;
    public AppGroup Group {get;set;}
    public Guid GroupId {get;set;}

}
