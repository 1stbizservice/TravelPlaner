
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Models.App;

namespace GroupManagement.Models.Group;
public class AppGroupMember
{
    public int Id {get;set;}
    public int? UserId {get;set;}
    public string InvitedEmail {get;set;} = string.Empty;
    public bool IsConfirmed {get => this.UserId is not null;}
    public AppRoles GroupRole {get;set;}
    public ICollection<AppGroup> Groups {get;set;} = [];

}
