using Microsoft.AspNetCore.Identity;
using Tp.Contracts.Group;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.Data;
public static class SeedData
{
    public static async Task SeedIdentity(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        using var scoped = serviceProvider.CreateScope();
        using var userManager = scoped.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        using var roleManager = scoped.ServiceProvider.GetRequiredService<RoleManager<AppUserRole>>();
        List<string> roles = [..Enum.GetValues<AppMemberRole>().Select(x=>x.ToString()), "ADMIN"];
        foreach(string role in roles )
        {
            if(!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new AppUserRole() {Name = role, NormalizedName = role.ToLower(), Description = role });
            }
        }
        var email = configuration["SAdmin:Email"];
        var admin = await userManager.FindByEmailAsync(email!);
        if (admin is null)
        {
            var password = configuration["SAdmin:Password"];
            admin = new AppUser()
            {
                Email = email,EmailConfirmed = true, UserName = email
            };
            var result = await userManager.CreateAsync(admin, password!);
            if (!result.Succeeded) throw new Exception("Cannot seed admin: " + string.Join(',', result.Errors.Select(x=>x.Description).ToList()));
            await userManager.AddToRoleAsync(admin, "ADMIN");
        }

    }
}
