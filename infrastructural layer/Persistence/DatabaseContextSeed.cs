using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;

namespace Persistence_Layer.Persistence;

public static class DatabaseContextSeed
{
    public static async Task SeedDatabaseAsync(ApplicationDbContext context, UserManager<User> userManager, RoleManager<Role> roleManager)
    {
        if (!userManager.Users.Any())
        {
            var RoleId = roleManager.Roles.First(r => r.NormalizedName == "ADMIN").Id;
            var user = new User() { UserName = "admin", Email = "admin@admin.com", EmailConfirmed = true, RoleId = RoleId };

            await userManager.CreateAsync(user, "Password@1");
        }

        Role[] rolestoAdd =
        [
            new()
        {
            Id = Guid.NewGuid().ToString(),
            Name =  "Admin",
            NormalizedName =  "ADMIN",
        }, new()
        {
            Id = Guid.NewGuid().ToString(),
            Name =  "Owner",
            NormalizedName =  "OWNER",
        }, new()
        {
            Id =  Guid.NewGuid().ToString(),
            Name =  "User",
            NormalizedName =  "USER",
        }
        ];
        foreach (var role in rolestoAdd)
        {
            if (! await roleManager.RoleExistsAsync(role.Name!))
            {
                await roleManager.CreateAsync(role);
            }   
        }
        await context.SaveChangesAsync();
    }
}
