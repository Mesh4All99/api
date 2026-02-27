using Application_Layer.Helper;
using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Hosting;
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
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _conf;
    private readonly ITemplateService _templateService;
    private readonly IEmailService _emailService;

    public AuthService(UserManager<User> userManager, RoleManager<Role> roleManager,
        ApplicationDbContext context, IWebHostEnvironment env, IConfiguration conf,
        ITemplateService templateService, IEmailService emailService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _env = env;
        _conf = conf;
        _templateService = templateService;
        _emailService = emailService;
    }
    public async Task<IdentityResult> CreateUserAsync(RegisterDTO user)
    {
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
            Avatar = Path.Combine( _env.WebRootPath, "images/global/default.jpg"),
            Status = UserStatus.Active,
            DeviceToken = user.DeviceToken
        };
        // Validating user Result
        var result = await _userManager.CreateAsync(createdUser, user.Password);
        if (!result.Succeeded) return result;
        
        var roleResult = await _userManager.AddToRoleAsync(createdUser, roleName);

        if (!roleResult.Succeeded) return roleResult;
        
        // if the process succeed, generate a confirmation token.
        
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(createdUser);
        var param = new Dictionary<string, string?>()
        {
            { "token", token },
            { "email", user.Email },
        };
        const string url = "https://localhost:5001/Authentication/EmailConfirm";
        var encodedToken = QueryHelpers.AddQueryString(url, param);
        
        var emailBody = _templateService.ReplaceInTemplate(await _templateService.GetTemplateAsync(TemplateConstants.ConfirmEmail),new Dictionary<string, string> { { "{UserUserName}", user.Username }, { "{Token}",encodedToken } });
        await _emailService.SendEmailAsync(EmailMessage.Create(user.Email,emailBody,"طلب تأكيد البريد الإلكتروني الخاصة بك"));
        
        return result;
    }

    public async Task<AuthenticationResult> LoginAsync(LoginDto model)
    {
        var user = await _userManager.Users.Include(r => r.Role).FirstOrDefaultAsync(x => x.Email == model.Email);
        if (user == null) return new AuthenticationResult() { IsSuccess = false, ErrorMessage = "لم يتم إجاد المستخدم"};
        var verified = await _userManager.CheckPasswordAsync(user, model.Password);
        if (!verified) return new AuthenticationResult() { IsSuccess = false, ErrorMessage = "حدث خطاء بالتحقق" };
        
        var confirmed = await _userManager.IsEmailConfirmedAsync(user);
        if (!confirmed)
        {
            return new AuthenticationResult(){IsSuccess = false,ErrorMessage = "يرجى تأكيد البريد الإلكتروني، ثم عاود مجدداً"};
        }
        
        var token = JwtHelper.AccessToken(user, _conf);
        
        var refreshToken = new RefreshTokenEntity()
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = new JwtHelper().RefreshToken(),
            ExpiresOnUtc = DateTime.UtcNow.AddDays(7)
        };
        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return new AuthenticationResult() { IsSuccess = true, Token = new TokenDTO(token, refreshToken.Token) };
    }

    public async Task<AuthenticationResult> RefreshToken(string refreshToken)
    {
        RefreshTokenEntity? refreshTokens = await _context.RefreshTokens
            .Include(r => r.User)
            .ThenInclude(r => r.Role)
            .FirstOrDefaultAsync(x => x.Token == refreshToken);
        if (refreshTokens is null || refreshTokens.ExpiresOnUtc <= DateTime.UtcNow)
        {
            return new AuthenticationResult() { IsSuccess = false, ErrorMessage = "لقد انتهت مدة صلاحية التوكين" };
        }

        var accessToken = JwtHelper.AccessToken(refreshTokens.User, _conf);
        refreshTokens.Token = new JwtHelper().RefreshToken();
        refreshTokens.ExpiresOnUtc = DateTime.UtcNow.AddDays(7);

        await _context.SaveChangesAsync();
        return  new AuthenticationResult(){IsSuccess = true,Token = new TokenDTO(accessToken,refreshTokens.Token)};
    }

    public async Task<AuthenticationResult> ForgetPasswordAsync(ForgetPasswordDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email!);
        if (user == null) return new AuthenticationResult() { IsSuccess = false, ErrorMessage = "لم يتم إجاد المستخدم المطلوب" };
        
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var param = new Dictionary<string, string?>()
        {
            { "token", token },
            { "email", user.Email! },
        };
        const string url = "https://localhost:5001/Authentication/ResetPassword";
        var callback = QueryHelpers.AddQueryString(url, param);
        
        var emailBody = _templateService.ReplaceInTemplate(await _templateService.GetTemplateAsync(TemplateConstants.ForgetEmailTemp),new Dictionary<string, string> { { "{UserUserName}", user.UserName! }, { "{Token}",callback } });
        await _emailService.SendEmailAsync(EmailMessage.Create(user.Email!,emailBody,"طلب إعادة تعيين كلمة المرور الخاصة بك"));
        return new AuthenticationResult(){IsSuccess = true};
    }

    public async Task<AuthenticationResult> ResetPasswordAsync(PasswordResetDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email!);
        if (user == null) return new AuthenticationResult() { IsSuccess = false, ErrorMessage = "لم يتم إجاد المستخدم المطلوب" };
        var result = await _userManager.ResetPasswordAsync(user,model.Token!, model.Password!);
        return new AuthenticationResult(){IsSuccess = true};
    }

    public async Task<bool> isEmailVerified(isEmailVerifiedDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.email);
        if (user == null) throw new Exception("لم يتم إجاد المستخدم");
        var result = await _userManager.IsEmailConfirmedAsync(user!);
        return result;
    }

    public async Task<AuthenticationResult> EmailConfirm(string email, string token)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return new AuthenticationResult() { IsSuccess = false, ErrorMessage = "user not found"};
        var result = await _userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded) return new AuthenticationResult() { IsSuccess = false, ErrorMessage = "عملية التحقق لم تتم" };
        return new AuthenticationResult() {IsSuccess = true,IdentityResult =  result};
    }
}