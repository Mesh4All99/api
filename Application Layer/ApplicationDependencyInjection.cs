using Application_Layer.Common.Email;
using Application_Layer.Services;
using Application_Layer.Services.BackgroundServices;
using Application_Layer.Services.Impl;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using N_Tier.Application.Services;

namespace Application_Layer;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddServices();
        return services;
    }

    private static void AddServices(this IServiceCollection services)
    {
        // Scoped Lifetime
        services.AddHttpContextAccessor();
        services.AddScoped<IAuthService,AuthService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<ITemplateService, TemplateService>();
        services.AddScoped<IUserSettingsService, UserSettingsService>();
        services.AddScoped<IPlaceService, PlaceService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IRateService, RateService>();
        services.AddScoped<IFavouriteService, FavouriteService>();
        services.AddScoped<ISubCategoryService, SubCategoryService>();
        services.AddScoped<IUrlProvider, UrlProvider>();
        services.AddScoped<IEmailSender, EmailSender>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        
        // singleton lifetime
        services.AddSingleton<IEmailQueue, EmailQueue>();
        
        // transient lifetime
        
        // background services
        services.AddHostedService<EmailBackgroundWorker>();
        services.AddHostedService<UserCleanupService>();
        services.AddScoped<IStoreManagementService, StoreManagementService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<IOwnerDashboardService, OwnerDashboardService>();
        services.AddScoped<IRequestService, RequestService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();
        services.AddScoped<IFavouriteService, FavouriteService>();
        services.AddScoped<IRateService, RateService>();
        services.AddScoped<ISubCategoryService, SubCategoryService>();
        services.AddScoped<IUrlProvider, UrlProvider>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IEmailSender, EmailSender>();





    }

    public static void AddEmailConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(configuration.GetSection("SmtpSettings").Get<SmtpSettings>());
    }

    public static void RegisterWwwRoot(IWebHostEnvironment env)
    {
        var wwwrootPath = Path.Combine(env.ContentRootPath, "wwwroot");
        if (!Directory.Exists(wwwrootPath))
        {
            Directory.CreateDirectory(wwwrootPath);
        }

        Directory.CreateDirectory(Path.Combine(env.WebRootPath, "images/global"));
    }
}
