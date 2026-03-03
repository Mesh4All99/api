using Domain_Layer.Entities;
using Microsoft.AspNetCore.Identity;

namespace Persistence_Layer.Persistence.SeedClasses;

public static class UsersDatabaseSeed
{
    public static async Task SeedDatabaseAsync(ApplicationDbContext context, UserManager<User> userManager, RoleManager<Role> roleManager)
    {
        if (!userManager.Users.Select(r => r.Role.Name!.ToLower() == "admin").Any())
        {
            var roleId = roleManager.Roles.First(r => r.NormalizedName == "ADMIN").Id;
            var user = new User() { UserName = "admin", Email = "admin@admin.com", EmailConfirmed = true, RoleId = roleId };
            await userManager.CreateAsync(user, "Password@1");
        }

        await context.SaveChangesAsync();
    }
}