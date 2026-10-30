using Tp.Contracts;
using Tp.EF.AuditingConfig;
using Tp.GroupManagement.GroupScoped;

namespace Tp.GroupManagement.Models.Group;
public class AppGroup : IAuditable
{
    public Guid Id {get;set;}

    public int OwnerId {get;set;}
    public string Name {get;set;} = string.Empty;
    public string Description {get;set;} = string.Empty;
    public UserTier Tier {get;set;}
    public List<AppGroupMember> Members {get;set;} = [];
    public DateTime CreatedAt {get;set;}
    public int CreatedBy {get;set;}
    public DateTime ModifiedAt {get;set;}
    public int ModifiedBy {get;set;}

}
