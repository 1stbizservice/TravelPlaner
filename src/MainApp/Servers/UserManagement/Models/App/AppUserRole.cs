using Microsoft.AspNetCore.Identity;

namespace UserManagement.Models.App;
public class AppUserRole: IdentityRole<int>
{

    public string Description {get;set;} = string.Empty;

}