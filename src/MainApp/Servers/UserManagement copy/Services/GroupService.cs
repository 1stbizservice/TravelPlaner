using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Models.App;
using UserManagement.Models.Base;
using UserManagement.Models.Group;
using UserManagement.Services.Handler;

namespace UserManagement.Services;
public class GroupService(ICurrentUser CurrentUser, GroupDbContext dbContext, ILogger<UserService> logger)
{
    public async Task CreateNewGroup(string name, string description, List<AppGroupMember>? members)
    {
        var newGroup = new AppGroup {OwnerId = CurrentUser.Id, Name = name, Description = description, Tier = CurrentUser.Tier};
        if (members is not null) newGroup.Members = members;
        dbContext.Groups.Add(newGroup);
        await dbContext.SaveChangesAsync();
        logger.LogInformation("added new group {groupName}", name);
    }
    public async Task AddMemberToGroup(int groupId, List<AppGroupMember> members)
    {
        var currentGroup = await dbContext.Groups.FirstOrDefaultAsync(x=>x.Id == groupId) ?? throw new EnumerableException<string>(["group is deleted or changed"]);
        currentGroup.Members.AddRange(members);
        await dbContext.SaveChangesAsync();
        logger.LogInformation("added {number} members to group {groupName}", members.Count, currentGroup.Name);
    }
    public async Task RemoveMemberFromGroup(int groupId, int memberId )
    {
        await dbContext.Members.Where(m=>m.Id==memberId && m.Groups.Any(g=>g.Id == groupId)).ExecuteDeleteAsync();
        logger.LogInformation("remove member {memberId} from group {id}",memberId, groupId);
    }
    public async Task ConfirmMemberUser(int memberId)
    {
        var member = await dbContext.Members.FirstOrDefaultAsync(x=>x.Id == memberId) ?? throw new EnumerableException<string>(["member is deleted or changed"]);
        member.UserId = CurrentUser.Id;
        await dbContext.SaveChangesAsync();
        logger.LogInformation("confirmed user {number} for member {id}", member.UserId, memberId);
    }
    public async Task<List<AppGroup>> GetUserGroups()
    {
        return await dbContext.Groups.Where(g=>g.Members.Any(m=>m.UserId==CurrentUser.Id)).ToListAsync();
    }
    public async Task<AppRoles> GetUserRole(int groupId)
    {
        try
        {
            return await dbContext.Members.Where(m=>m.UserId == CurrentUser.Id && m.Groups.Any(g=>g.Id == groupId)).Select(m=>m.GroupRole).FirstAsync();

        } catch (Exception e)
        {
            throw new EnumerableException<string>(["member is deleted or changed from group"]);
        }
    }
}