using Domain_Layer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistence_Layer.Persistence.SeedClasses;

namespace Persistence_Layer.Persistence;

public static class AutomatedMigration
{
    public static async Task MigrateAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        if ((await context.Database.GetPendingMigrationsAsync()).Any()) await context.Database.MigrateAsync();

        var userManager = services.GetRequiredService<UserManager<User>>();
        
        var roleManager = services.GetRequiredService<RoleManager<Role>>();


        await DirectoratesAndDistricts.SeedDatabaseAsync(context);
        await DatabaseSeed.SeedDatabaseAsync(context, userManager, roleManager);
        await UsersDatabaseSeed.SeedDatabaseAsync(context, userManager, roleManager);
        await PlacesSeed.SeedDatabaseAsync(context,userManager);
    }
}
