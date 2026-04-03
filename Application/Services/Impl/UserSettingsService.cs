using Microsoft.AspNetCore.Http;
using Application_Layer.Models.ReciveDTOs.UsersettingsController;
using Ardalis.Result;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class UserSettingsService : IUserSettingsService
{
    private readonly UserManager<User> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly ICurrentUserService _currentUser;
    private readonly IUrlProvider _urlProvider;
    private readonly IEmailQueue _emailQueue;

    public UserSettingsService(UserManager<User> userManager,ICurrentUserService currentUserService, ApplicationDbContext context,
        IWebHostEnvironment env, IUrlProvider urlProvider, IEmailQueue emailQueue)
    {
        _currentUser = currentUserService;
        _userManager = userManager;
        _context = context;
        _env = env;
        _urlProvider = urlProvider;
        _emailQueue = emailQueue;
    }
    public async Task<Result<string>> ChangePasswordAsync(ChangePasswordDto model)
    {
        var user = await _currentUser.GetUserAsync();
        if (user == null)
        {
            return Result<string>.Unauthorized();
        }
        var result = await _userManager.ChangePasswordAsync(user,model.OldPassword,model.NewPassword);
        
        if (!result.Succeeded) 
        {
            var validationErrors = result.Errors
                .Select(e => new ValidationError { Identifier = e.Code, ErrorMessage = e.Description })
                .ToList();

            return Result.Invalid(validationErrors);
        }
        return Result.Success();
    }

    public async Task<Result<string>> ChangeProfile(UserProfileChangeDto model)
    {
        var user = await _currentUser.GetUserAsync();
        if (user == null)
        {
            return Result<string>.Unauthorized();
        }
        if (!string.IsNullOrWhiteSpace(model.UserName))
        {
            user?.UserName = model.UserName;
        }

        if (!string.IsNullOrWhiteSpace(model.Bio))
        {
            user?.Bio = model.Bio;
        }

        if (!string.IsNullOrWhiteSpace(model.UserName) && !string.IsNullOrWhiteSpace(model.UserName))
        {
            user?.UserName = model.UserName;
            user?.Bio = model.Bio;
        }

        await _context.SaveChangesAsync();
        return Result.Success();
    }
    
    public async Task<Result<string>> ChangeAvatar(IFormFile file)
    {
        var user = await _currentUser.GetUserAsync();
    
        if (user == null)
        {
            return Result<string>.Unauthorized();
        }
        if (file.Length == 0)
        {
            return Result.Invalid(new ValidationError("Please select a valid image file."));
        }
        
        long maxFileSize = 1 * 1024 * 1024;

        if (file.Length > maxFileSize)
        {
            return Result<string>.Invalid(new ValidationError("File size exceeds 1MB."));
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var fileExtension = Path.GetExtension(file.FileName).ToLower();
    
        if (!allowedExtensions.Contains(fileExtension))
        {
            return Result.Invalid(new ValidationError("File extension not allowed. Please use .jpg, .jpeg, or .png."));
        }

        string uploadsFolder = Path.Combine(_env.WebRootPath, $"images/{user.Email}");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        string uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        await using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        var baseUrl = _urlProvider.GetBaseUrl();
        var avatarUrl = $"{baseUrl}/images/{user.Email}/{uniqueFileName}";
    
        user.Avatar = avatarUrl;
        await _context.SaveChangesAsync();

        return Result.Success(avatarUrl);
    }

    public async Task<Result> Deactivate()
    {
        var baseUrl = _urlProvider.GetBaseUrl();
        var user = await _currentUser.GetUserAsync();
        if (user == null)
        {
            return Result.Forbidden();
        }
        user.DeletedAt = DateTime.UtcNow;
        user.Status = UserStatus.PendingDeletion;
        
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return Result.Error("An error occurred while updating the account status.");
        }
        _emailQueue.Enqueue(async sp =>
        {
            var emailSenderService = sp.GetRequiredService<IEmailSender>();
            await emailSenderService.DeactivateAccountAsync(user, baseUrl);
        });
        
        return Result.Success();
    }

    public async Task<Result> Reactivate(string email)
    {
        var baseUrl = _urlProvider.GetBaseUrl();
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Unauthorized();
        }
        user.DeletedAt = null;
        user.Status = UserStatus.Active;
        await _context.SaveChangesAsync();
        
        _emailQueue.Enqueue(async sp =>
        {
            var emailSenderService = sp.GetRequiredService<IEmailSender>();
            await emailSenderService.ReactivateAccountAsync(user, baseUrl);
        });
        
        return Result.Success();
    }
}