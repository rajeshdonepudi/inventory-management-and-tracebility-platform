using Inventory.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace IMTP.Api;

public static class RoleSeeder
{
    public static readonly string Admin = "Admin";
    public static readonly string Manager = "Manager";
    public static readonly string Viewer = "Viewer";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // Ensure roles exist
        foreach (var role in new[] { Admin, Manager, Viewer })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Assign Admin to the first registered user if no Admin exists
        var admins = await userManager.GetUsersInRoleAsync(Admin);
        if (admins.Count == 0)
        {
            var firstUser = userManager.Users.OrderBy(u => u.Id).FirstOrDefault();
            if (firstUser != null)
            {
                var currentRoles = await userManager.GetRolesAsync(firstUser);
                if (currentRoles.Any())
                    await userManager.RemoveFromRolesAsync(firstUser, currentRoles);
                await userManager.AddToRoleAsync(firstUser, Admin);
            }
        }
    }
}
