

namespace Persistence_Layer;

public static class InfrastrucureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataBase(configuration);
        services.AddIdentity();
        services.AddServices();
        
        return services;
    }
    
    private static void AddDataBase(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseConfig =  configuration.GetSection("Database").Get<DatabaseModel>();
        if (databaseConfig == null)
        {
            throw new InvalidOperationException("Database configuration is invalid");
        }
        
        services.AddDbContext<ApplicationDbContext>(opt =>
        {
            opt.UseNpgsql(databaseConfig.ConnectionString, options =>
            {
                options.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
            });
        });
    }

    private static void AddServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IReadRepository<>), typeof(ReadRepository<>));
        services.AddScoped(typeof(IWriteRepository<>), typeof(WriteRepository<>));
    }

    private static void AddIdentity(this IServiceCollection services)
    {
        services.AddIdentityCore<User>()
            .AddRoles<Role>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();
        
                services.Configure<IdentityOptions>(options =>
                {
                    options.SignIn.RequireConfirmedAccount = true;
                    
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequiredLength = 8;
        
                    options.User.AllowedUserNameCharacters =
                        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+ ";
                    options.User.RequireUniqueEmail = true;
                });

                services.Configure<DataProtectionTokenProviderOptions>(opt =>
                {
                    opt.TokenLifespan = TimeSpan.FromHours(1);
                });
    }
}

public class DatabaseModel
{
    public string? ConnectionString { get; set; }
}
