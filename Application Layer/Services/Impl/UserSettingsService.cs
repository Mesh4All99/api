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
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public UserSettingsService(UserManager<User> userManager,  IHttpContextAccessor contextAccessor, ApplicationDbContext context,
        IWebHostEnvironment env)
    {
        _userManager = userManager;
        _contextAccessor = contextAccessor;
        _context = context;
        _env = env;
    }
    public async Task<ApiResult<string>> ChangePasswordAsync(ChangePasswordDto model)
    {
        var claimsPrincipal = _contextAccessor.HttpContext?.User;
        if (claimsPrincipal == null)
            return ApiResult<string>.Failure(new List<string>()
                { "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" });
        var user = await _userManager.GetUserAsync(claimsPrincipal);
        if (user == null)
        {
            return ApiResult<string>.Failure(new List<string>() {"لم نتمكن من إجاد الشخص المطلوب تأكد مرة اخرى وعاود المحاولة"});
        }
        var result = await _userManager.ChangePasswordAsync(user,model.OldPassword,model.NewPassword);
        if (!result.Succeeded) return ApiResult<string>.Failure(new List<string>(){"لم نتمكن من تغير كلمة السر"});
        return ApiResult<string>.Success("");
    }

    public async Task<ApiResult<string>> ChangeProfile(UserProfileChangeDto model)
    {
        var claimsPrincipal = _contextAccessor.HttpContext?.User;
        if (claimsPrincipal == null)
            return ApiResult<string>.Failure(new List<string>()
                { "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" });
        var user = await _userManager.GetUserAsync(claimsPrincipal);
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
        var request = _contextAccessor.HttpContext?.Request;

        if (request == null) return ApiResult<string>.Failure(new List<string> {"لم نتمكن من الحصول على معلومات الطلب الحالي."});
        
        var baseUrl = $"{request.Scheme}://{request.Host}";
        
        var claimsPrincipal = _contextAccessor.HttpContext?.User;
        if (claimsPrincipal == null)
            return ApiResult<string>.Failure(new List<string>()
                { "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" });
        var user = await _userManager.GetUserAsync(claimsPrincipal);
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
        var request = _contextAccessor.HttpContext?.Request;
    
        if (request == null) return ApiResult<string>.Failure(new List<string> {"لم نتمكن من الحصول على معلومات الطلب الحالي."});
        
        var claimsPrincipal = _contextAccessor.HttpContext?.User;
        if (claimsPrincipal == null)
            return ApiResult<string>.Failure(new List<string>()
                { "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" });
        var user = await _userManager.GetUserAsync(claimsPrincipal);
        if (user == null)
        {
            return ApiResult<string>.Failure(new List<string>()
                { "الشخص المطلوب غير موجود" });
        }
        user.DeletedAt = DateTime.UtcNow;
        user.Status = UserStatus.PendingDeletion;
        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("");
        //return ApiResult<string>.Success("لقد تم تعطيل الحساب لمدة 30 يوماً، بعد ذلك سوف يتم حذفه نهائياً، يمكنك طلب إعادة تفعيل الحساب قبل إنتهاء المدة المحددة.");
    }

    public async Task<ApiResult<string>> Reactivate()
    {
        var request = _contextAccessor.HttpContext?.Request;

        if (request == null)
            return ApiResult<string>.Failure(new List<string> { "لم نتمكن من الحصول على معلومات الطلب الحالي." });

        var claimsPrincipal = _contextAccessor.HttpContext?.User;
        if (claimsPrincipal == null)
            return ApiResult<string>.Failure(new List<string>
                { "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" });
        var user = await _userManager.GetUserAsync(claimsPrincipal);
        if (user == null)
            return ApiResult<string>.Failure(new List<string>
                { "الشخص المطلوب غير موجود" });

        user.DeletedAt = null;
        user.Status = UserStatus.Active;
        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("");
    }
}