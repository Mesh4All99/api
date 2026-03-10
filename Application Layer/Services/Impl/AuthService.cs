using Application_Layer.Helper;
using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _conf;
    private readonly IUrlProvider _urlProvider;
    private readonly IEmailSender  _emailSender;

    public AuthService(UserManager<User> userManager, RoleManager<Role> roleManager,
        ApplicationDbContext context, IConfiguration conf, IUrlProvider urlProvider, IEmailSender emailSender)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _conf = conf;
        _urlProvider = urlProvider;
        _emailSender = emailSender;
    }
    public async Task<ApiResult<IdentityResult>> CreateUserAsync(RegisterDTO user)
    {
        var baseUrl = _urlProvider.GetBaseUrl();
        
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
        
        await _emailSender.SendConfirmationEmailAsync(createdUser);
        
        return ApiResult<IdentityResult>.Success(result);
    }

    public async Task<ApiResult<TokenDto>> LoginAsync(LoginDto model)
    {

        var baseUrl = _urlProvider.GetBaseUrl();
        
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

    // طلب نسيت كلمة المرور إلى الايميل
    public async Task<ApiResult<string>> ForgetPasswordAsync(ForgetPasswordDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email!);
        if (user == null) return ApiResult<string>.Failure(new List<string>{ "لم يتم إجاد المستخدم المطلوب" });

        await _emailSender.SendForgotPasswordEmailAsync(user);
        return ApiResult<string>.Success("");
    }
    // إعادة تعين كلمة المرور من الطلب بالايميل.
    public async Task<ApiResult<IdentityResult>> ResetPasswordAsync(PasswordResetDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email!);
        if (user == null) return ApiResult<IdentityResult>.Failure(new List<string>{"لم يتم إجاد المستخدم المطلوب" });
        var result = await _userManager.ResetPasswordAsync(user,model.Token!, model.Password!);
        return ApiResult<IdentityResult>.Success(result);
    }

    public async Task<ApiResult<bool>> IsEmailVerified(isEmailVerifiedDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.email);
        if (user == null) return ApiResult<bool>.Failure(new List<string> { "المستخدم غير موجود" });
        var result = await _userManager.IsEmailConfirmedAsync(user!);
        return ApiResult<bool>.Success(result);
    }
    public async Task<ApiResult<IdentityResult>> EmailConfirm(string email, string token)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return ApiResult<IdentityResult>.Failure(new List<string>{"لم نتمكن من إجاد المستخدم"});
        var result = await _userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded) return ApiResult<IdentityResult>.Failure(new List<string>{"عملية التحقق لم تتم" });
        return ApiResult<IdentityResult>.Success(result);
    }

    public async Task<ApiResult<string>> ResendEmailConfirmation(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return ApiResult<string>.Failure(new List<string> {"لم يتم إجاد المستخدم المطلوب بالاي دي المعطى"});

        if (user.EmailConfirmed)
        {
            return ApiResult<string>.Failure(new List<string> { "هذا الحساب قد تم تفعيله." });
        }
        await _emailSender.SendConfirmationEmailAsync(user);
        return ApiResult<string>.Success("تم إرسال الطلب.");
    }
}