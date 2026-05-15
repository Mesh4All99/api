using Application_Layer.Services.CommunicationsAndNotifications;
using Application_Layer.Services.InfrastructureAndUtilities;

namespace Application_Layer.Services.IdentityAndAccess;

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
            return Result.Invalid(new ValidationError("الرجاء اختيرا صورة صحيحة"));
        }
        
        long maxFileSize = 1 * 1024 * 1024;

        if (file.Length > maxFileSize)
        {
            return Result<string>.Invalid(new ValidationError("حجم الملف اكبر من 1 ميقا، الرجاء ادخال اقل من ذلك"));
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var fileExtension = Path.GetExtension(file.FileName).ToLower();
    
        if (!allowedExtensions.Contains(fileExtension))
        {
            return Result.Invalid(new ValidationError("نوع الملف ليس من الانواع التالية jpg او jpeg, او png."));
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
            return Result.Unauthorized();
        }

        if (user.Role.Name != "Admin")
        {
            user.DeletedAt = DateTime.UtcNow;
            user.Status = UserStatus.PendingDeletion;
        }
        else
        {
            return Result.Conflict("لايمكن للمستخدم هذا عمل تعطيل للحساب");
        }
        
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return Result.Invalid(new ValidationError("لم يستطع الخادم حفظ البيانات الجديدة"));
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
