using System.Security.Claims;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;

namespace Persistence_Layer.Persistence;

public static class DatabaseContextSeed
{
    public static async Task SeedDatabaseAsync(ApplicationDbContext context, UserManager<User> userManager, RoleManager<Role> roleManager)
    {
        Role[] rolesToAdd =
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
        foreach (var role in rolesToAdd)
        {
            if (! await roleManager.RoleExistsAsync(role.Name!))
            {
                await roleManager.CreateAsync(role);
            }   
        }
        await context.SaveChangesAsync();
        
        
        if (!userManager.Users.Any())
        {
            var roleId = roleManager.Roles.First(r => r.NormalizedName == "ADMIN").Id;
            var user = new User() { UserName = "admin", Email = "admin@admin.com", EmailConfirmed = true, RoleId = roleId };
           

            await userManager.CreateAsync(user, "Password@1");
        }

        var names = new ArrayOfNames();
        if (!context.Categories.Any())
        {
            foreach (var placeName in names.Names)
            {
                if (context.Categories.Any(x => x.CategoryName == placeName)){continue;}
                var categories = new List<Category>()
                {
                    new()
                    {
                        CategoryName =  placeName
                    }
                };
                await context.Categories.AddRangeAsync(categories);
            }
            await context.SaveChangesAsync();
        }
    }
}
