using Microsoft.Extensions.Hosting;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.BackgroundServices;

public class UserCleanupService(ApplicationDbContext dbContext) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var expiryDate = DateTime.UtcNow.AddDays(-30);
            var usersToDelete = dbContext.Users
                .Where(u => u.DeletedAt != null && u.DeletedAt <= expiryDate);

            dbContext.Users.RemoveRange(usersToDelete);
            
            await dbContext.SaveChangesAsync(stoppingToken);

            await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
        }
    }
}