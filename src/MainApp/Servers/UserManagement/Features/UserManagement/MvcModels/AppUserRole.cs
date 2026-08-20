using Microsoft.AspNetCore.Identity;

namespace Tp.UserManagement.Models.App;
public enum AppRoles
{
    PRIMARY, PARTICIPANT
}
public class AppUserRole: IdentityRole<int>
{
    public string Description {get;set;} = string.Empty;

}