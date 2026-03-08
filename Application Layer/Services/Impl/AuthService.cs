using Application_Layer.Helper;
using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using N_Tier.Application.Common.Email;
using N_Tier.Application.Services;
using N_Tier.Application.Templates;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class AuthService : IAuthService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _conf;
    private readonly ITemplateService _templateService;
    private readonly IEmailService _emailService;

    public AuthService(IHttpContextAccessor httpContextAccessor,UserManager<User> userManager, RoleManager<Role> roleManager,
        ApplicationDbContext context, IWebHostEnvironment env, IConfiguration conf,
        ITemplateService templateService, IEmailService emailService)
    {
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _conf = conf;
        _templateService = templateService;
        _emailService = emailService;
    }
    public async Task<ApiResult<IdentityResult>> CreateUserAsync(RegisterDTO user)
    {
        var request = _httpContextAccessor.HttpContext?.Request;

        if (request == null) return ApiResult<IdentityResult>.Failure(new List<string>() {"لم نتمكن من الحصول على الرابط الاساسي"});
        
        var baseUrl = $"{request.Scheme}://{request.Host}";
        
        // Getting RoleName
        var roleName = user.UserType.ToString();
        var role = await _roleManager.Roles.FirstAsync(r => r.Name == roleName);
        var roleId = role.Id;
        
        // Creating User
        var createdUser = new User()
        {
            UserName = user.Username,
            Email = user.Email,
            RoleId = roleId,
            Avatar = Path.Combine(baseUrl, "images/global/default.jpg"),
            Status = UserStatus.Active,
            DeviceToken = user.DeviceToken
        };
        // Validating user Result
        var result = await _userManager.CreateAsync(createdUser, user.Password);
        if (!result.Succeeded) return ApiResult<IdentityResult>
            .Failure(new List<string>{result.Errors.First().Description});
        
        var roleResult = await _userManager.AddToRoleAsync(createdUser, roleName);

        if (!roleResult.Succeeded) return ApiResult<IdentityResult>.Failure(new List<string>{result.Errors.First().Description});
        
        // if the process succeed, generate a confirmation token.
        
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(createdUser);
        var param = new Dictionary<string, string?>
        {
            { "token", token },
            { "email", user.Email },
        };
        string url = $"{baseUrl}/Authentication/EmailConfirm";
        var encodedToken = QueryHelpers.AddQueryString(url, param);
        
        var emailBody = _templateService.ReplaceInTemplate(await _templateService.GetTemplateAsync(TemplateConstants.ConfirmEmail),new Dictionary<string, string> { { "{UserUserName}", user.Username }, { "{Token}",encodedToken } });
        await _emailService.SendEmailAsync(EmailMessage.Create(user.Email,emailBody,"طلب تأكيد البريد الإلكتروني الخاصة بك"));
        
        return ApiResult<IdentityResult>.Success(result);
    }

    public async Task<ApiResult<TokenDto>> LoginAsync(LoginDto model)
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        if (request == null) return ApiResult<TokenDto>.Failure(new List<string>{"لم يتم إجاد معلومات المستخدم"});
        var baseUrl = $"{request.Scheme}://{request.Host}";
        
        var user = await _userManager.Users.Include(r => r.Role).FirstOrDefaultAsync(x => x.Email == model.Email);
        if (user == null) return ApiResult<TokenDto>.Failure(new List<string>{"لم يتم إجاد المستخدم"});
        var verified = await _userManager.CheckPasswordAsync(user, model.Password);
        if (!verified) return ApiResult<TokenDto>.Failure(new List<string> { "أسم المستخدم او كلمة المرور خاطئة" });
        
        var confirmed = await _userManager.IsEmailConfirmedAsync(user);
        if (!confirmed)
        {
            return ApiResult<TokenDto>.Failure(new List<string> { "يرجى تأكيد البريد الإلكتروني، ثم عاود مجدداً" });
        }
        
        if (user.Status == UserStatus.PendingDeletion)
        {
            return ApiResult<TokenDto>.Failure(new List<string>
            {
                "لقد قمت بتعطيل حسابك سابقاً. أذا اردت إعادة تنشيك حسابك الرجاء قم بزيارة الرابط التالي",
                $"{baseUrl}/UserSettings/Reactivate"
            });
        }
        var token = JwtHelper.AccessToken(user, _conf);
        
        var refreshExpire = DateTime.UtcNow.AddDays(7);
        
        var refreshToken = new RefreshTokenEntity()
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = new JwtHelper().RefreshToken(),
            ExpiresOnUtc = refreshExpire
        };
        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();
        return ApiResult<TokenDto>.Success(new TokenDto {AccessToken =  token.AccessToken, AccessTokenExpiresInSec = token.ExpiresIn, RefreshToken = refreshToken.Token, RefreshTokenExpiresDateTime = refreshExpire});
    }

    public async Task<ApiResult<TokenDto>> RefreshToken(string refreshToken)
    {
        RefreshTokenEntity? refreshTokens = await _context.RefreshTokens
            .Include(r => r.User)
            .ThenInclude(r => r.Role)
            .FirstOrDefaultAsync(x => x.Token == refreshToken);
        if (refreshTokens is null || refreshTokens.ExpiresOnUtc <= DateTime.UtcNow)
        {
            return ApiResult<TokenDto>.Failure(new List<string> { "لقد انتهت مدة صلاحية التوكين" });
        }

        var token = JwtHelper.AccessToken(refreshTokens.User, _conf);
        refreshTokens.Token = new JwtHelper().RefreshToken();
        var refreshExpire = DateTime.UtcNow.AddDays(7);
        refreshTokens.ExpiresOnUtc = refreshExpire;

        await _context.SaveChangesAsync();
        return ApiResult<TokenDto>.Success(new TokenDto
            { AccessToken = token.AccessToken, AccessTokenExpiresInSec = token.ExpiresIn,RefreshToken = refreshTokens.Token,RefreshTokenExpiresDateTime = refreshExpire});
    }

    public async Task<ApiResult<string>> ForgetPasswordAsync(ForgetPasswordDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email!);
        if (user == null) return ApiResult<string>.Failure(new List<string>{ "لم يتم إجاد المستخدم المطلوب" });
        
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var param = new Dictionary<string, string?>()
        {
            { "token", token },
            { "email", user.Email! },
        };
        var url = $"{_httpContextAccessor.HttpContext?.Request.Scheme}://{_httpContextAccessor.HttpContext?.Request.Host}/Authentication/ResetPassword";
        var callback = QueryHelpers.AddQueryString(url, param);
        
        var emailBody = _templateService.ReplaceInTemplate(await _templateService.GetTemplateAsync(TemplateConstants.ForgetEmailTemp),new Dictionary<string, string> { { "{UserUserName}", user.UserName! }, { "{Token}",callback } });
        await _emailService.SendEmailAsync(EmailMessage.Create(user.Email!,emailBody,"طلب إعادة تعيين كلمة المرور الخاصة بك"));
        return ApiResult<string>.Success("");
    }

    public async Task<ApiResult<string>> ResetPasswordAsync(PasswordResetDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email!);
        if (user == null) return ApiResult<string>.Failure(new List<string>{"لم يتم إجاد المستخدم المطلوب" });
        var result = await _userManager.ResetPasswordAsync(user,model.Token!, model.Password!);
        return ApiResult<string>.Success("");
    }

    public async Task<bool> IsEmailVerified(isEmailVerifiedDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.email);
        if (user == null) throw new Exception("لم يتم إجاد المستخدم");
        var result = await _userManager.IsEmailConfirmedAsync(user!);
        return result;
    }

    public async Task<ApiResult<IdentityResult>> EmailConfirm(string email, string token)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return ApiResult<IdentityResult>.Failure(new List<string>{"لم نتمكن من إجاد المستخدم"});
        var result = await _userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded) return ApiResult<IdentityResult>.Failure(new List<string>{"عملية التحقق لم تتم" });
        return ApiResult<IdentityResult>.Success(result);
    }
}