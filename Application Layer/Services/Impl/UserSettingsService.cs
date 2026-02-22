using Application_Layer.Models;
using Microsoft.AspNetCore.Http;
using Application_Layer.Models.ReciveDTOs.UsersettingsController;
using Application_Layer.Models.SendDTO;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class UserSettingsService : IUserSettingsService
{
    private readonly UserManager<User> _userManager;
    private readonly IHttpContextAccessor _tca;
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public UserSettingsService(UserManager<User> userManager,  IHttpContextAccessor tca, ApplicationDbContext context,
        IWebHostEnvironment env)
    {
        _userManager = userManager;
        _tca = tca;
        _context = context;
        _env = env;
    }
    public async Task<AuthenticationResult> ChangePasswordAsync(ChangePasswordDto model)
    {
        var claimsPrincipal = _tca.HttpContext?.User;
        if (claimsPrincipal == null) return new AuthenticationResult{ ErrorMessage = "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" ,IsSuccess = false};
        var user = await _userManager.GetUserAsync(claimsPrincipal);
        var result = await _userManager.ChangePasswordAsync(user!,model.OldPassword,model.NewPassword);
        if (!result.Succeeded) return new AuthenticationResult{IsSuccess =  false,ErrorMessage = "لم نتمكن من تغير كلمة السر"};
        return new AuthenticationResult(){IsSuccess = true,IdentityResult =  result};
    }

    public async Task<AuthenticationResult> ChangeProfile(UserProfileChangeDto model)
    {
        var claimsPrincipal = _tca.HttpContext?.User;
        if (claimsPrincipal == null) return new AuthenticationResult{ ErrorMessage = "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" ,IsSuccess = false};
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
        return new AuthenticationResult{IsSuccess = true};
    }

    
    // new function.
    public async Task<UploadFileResult> ChangeAvatar(IFormFile file)
    {
        var claimsPrincipal = _tca.HttpContext?.User;
        if (claimsPrincipal == null) return new UploadFileResult(){ Message = "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" ,IsSuccess = false};
        var user = await _userManager.GetUserAsync(claimsPrincipal);
        if (user == null)
        {
            return new UploadFileResult() { IsSuccess = false,Message = "عملة تغير الصورة الشخصية فشلت"};
        }
        
        if (file.Length == 0)
            return new UploadFileResult(){IsSuccess = false,Message = "لم يتم إختيار صورة"};

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var fileExtention = Path.GetExtension(file.FileName).ToLower();
        if (!allowedExtensions.Contains(fileExtention))
            return new UploadFileResult() { IsSuccess = false, Message = "امتداد الملف غير مسموح به." };


        string uploadsFolder = Path.Combine(_env.WebRootPath, $"images/{user.Email}");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);
        
        string uniqueFileName = $"{DateTime.Now.Year}{DateTime.Now.Month}{DateTime.Now.Day}{DateTime.Now.Hour}{DateTime.Now.Minute}{DateTime.Now.Second}{DateTime.Now.Millisecond}{DateTime.Now.Microsecond}.{file.FileName.Split(".")[1]}";
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        await using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
             await file.CopyToAsync(fileStream);
        }
        
        user.Avatar = filePath;
        await _context.SaveChangesAsync();
        
        return new UploadFileResult() { IsSuccess = true };
    }
    
}