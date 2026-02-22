using Domain_Layer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Persistence_Layer.Persistence;

public static class AutomatedMigration
{
    public static async Task MigrateAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        if (context.Database.GetPendingMigrations().Any()) await context.Database.MigrateAsync();

        var userManager = services.GetRequiredService<UserManager<User>>();
        
        var roleManager = services.GetRequiredService<RoleManager<Role>>();
        
        await DatabaseContextSeed.SeedDatabaseAsync(context, userManager, roleManager);
    }
}
