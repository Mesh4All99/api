using Application_Layer.Models;
using Microsoft.AspNetCore.Http;
using Application_Layer.Models.ReciveDTOs.UsersettingsController;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class UserSettingsService : IUserSettingsService
{
    private readonly UserManager<User> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly ICurrentUserService _currentUser;
    private readonly IUrlProvider _urlProvider;
    private readonly IEmailSender _emailSender;

    public UserSettingsService(UserManager<User> userManager,ICurrentUserService currentUserService, ApplicationDbContext context,
        IWebHostEnvironment env, IUrlProvider urlProvider, IEmailSender emailSender)
    {
        _currentUser = currentUserService;
        _userManager = userManager;
        _context = context;
        _env = env;
        _urlProvider = urlProvider;
        _emailSender = emailSender;
    }
    public async Task<ApiResult<string>> ChangePasswordAsync(ChangePasswordDto model)
    {

        var user = await _currentUser.GetUserAsync();
        if (user == null)
        {
            return ApiResult<string>.Failure(new List<string> {"لم نتمكن من إجاد الشخص المطلوب تأكد مرة اخرى وعاود المحاولة"});
        }
        var result = await _userManager.ChangePasswordAsync(user,model.OldPassword,model.NewPassword);
        if (!result.Succeeded) return ApiResult<string>.Failure(new List<string>{"لم نتمكن من تغير كلمة السر"});
        return ApiResult<string>.Success("");
    }

    public async Task<ApiResult<string>> ChangeProfile(UserProfileChangeDto model)
    {
        var user = await _currentUser.GetUserAsync();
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
        return ApiResult<string>.Success("");
    }
    
    public async Task<ApiResult<string>> ChangeAvatar(IFormFile file)
    {
        var baseUrl = _urlProvider.GetBaseUrl();

        var user = await _currentUser.GetUserAsync();
        if (user == null)
        {
            return ApiResult<string>.Failure(new List<string>()
                { "الشخص المطلوب غير موجود إما تم حذف الحساب او تم تعليقه من قبل الادارة." });
        }
        if (file.Length == 0)
            return ApiResult<string>.Failure(new List<string>{ "الرجاء اختيار صورة." });

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var fileExtention = Path.GetExtension(file.FileName).ToLower();
        if (!allowedExtensions.Contains(fileExtention))
            return ApiResult<string>.Failure(new List<string>() {"امتداد الملف غير مسموح، اختر احد الامتدادات المسموحة."});


        string uploadsFolder = Path.Combine(_env.WebRootPath,$"images/{user.Email}");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);
        
        string uniqueFileName = $"{DateTime.Now.Year}{DateTime.Now.Month}{DateTime.Now.Day}{DateTime.Now.Hour}{DateTime.Now.Minute}{DateTime.Now.Second}{DateTime.Now.Millisecond}{DateTime.Now.Microsecond}.{file.FileName.Split(".")[^1]}";
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        await using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
             await file.CopyToAsync(fileStream);
        }
        
        user.Avatar= Path.Combine(baseUrl,$"images/{user.Email}/{uniqueFileName}");
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("");
    }

    public async Task<ApiResult<string>> Deactivate()
    {
        var user = await _currentUser.GetUserAsync();
        if (user == null)
        {
            return ApiResult<string>.Failure(new List<string>()
                { "الشخص المطلوب غير موجود" });
        }
        user.DeletedAt = DateTime.UtcNow;
        user.Status = UserStatus.PendingDeletion;
        
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return ApiResult<string>.Failure(result.Errors.Select(e => e.Description).ToList());
        
        await _emailSender.DeactivateAccountAsync(user);
        
        return ApiResult<string>.Success("");
    }

    public async Task<ApiResult<string>> Reactivate(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return ApiResult<string>.Failure(new List<string> { "لم نجد المستخدم المطلوب " });
        user.DeletedAt = null;
        user.Status = UserStatus.Active;
        await _context.SaveChangesAsync();
        
        await _emailSender.ReactivateAccountAsync(user);
        
        return ApiResult<string>.Success("");
    }
}