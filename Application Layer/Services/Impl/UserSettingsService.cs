using Application_Layer.Models;
using Microsoft.AspNetCore.Http;
using Application_Layer.Models.ReciveDTOs.UsersettingsController;
using Domain_Layer.Entities;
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
        this._contextAccessor = contextAccessor;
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
        if (model.UserName != null)
        {
            user?.UserName = model.UserName;
        }

        if (model.Bio != null)
        {
            user?.Bio = model.Bio;
        }

        if (model.UserName != null && model.Bio != null)
        {
            user?.UserName = model.UserName;
            user?.Bio = model.Bio;
        }

        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("");
    }
    
    // new function.
    public async Task<ApiResult<string>> ChangeAvatar(IFormFile file)
    {
        var request = _contextAccessor.HttpContext?.Request;

        if (request == null) return ApiResult<string>.Failure(new List<string>() {"لم نتمكن من الحصول على الرابط الاساسي"});
        
        var baseUrl = $"{request.Scheme}://{request.Host}";
        
        var claimsPrincipal = _contextAccessor.HttpContext?.User;
        if (claimsPrincipal == null)
            return ApiResult<string>.Failure(new List<string>()
                { "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" });
        var user = await _userManager.GetUserAsync(claimsPrincipal);
        if (user == null)
        {
            return ApiResult<string>.Failure(new List<string>()
                { "لم نتمكن من تحديث الصورة الشخصية الرجاء التحدث للدعم الفني او المحاولة لاحقاً." });
        }

        if (file.Length == 0)
            return ApiResult<string>.Failure(new List<string>() { "الرجاء اختيار صورة." });

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var fileExtention = Path.GetExtension(file.FileName).ToLower();
        if (!allowedExtensions.Contains(fileExtention))
            return ApiResult<string>.Failure(new List<string>() {"امتداد الملف غير مسموح، اختر احد الامتدادات المسموحة."});


        string uploadsFolder = Path.Combine(_env.WebRootPath,$"images/{user.Email}");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);
        
        string uniqueFileName = $"{DateTime.Now.Year}{DateTime.Now.Month}{DateTime.Now.Day}{DateTime.Now.Hour}{DateTime.Now.Minute}{DateTime.Now.Second}{DateTime.Now.Millisecond}{DateTime.Now.Microsecond}.{file.FileName.Split(".")[1]}";
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        await using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
             await file.CopyToAsync(fileStream);
        }
        
        user.Avatar= Path.Combine(baseUrl,$"images/{user.Email}/{uniqueFileName}");
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("");
    }
    
}