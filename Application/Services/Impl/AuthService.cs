using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Ardalis.Result;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _conf;
    private readonly IUrlProvider _urlProvider;
    private readonly IEmailQueue _emailQueue;
    private readonly ICurrentUserService _currentUser;

    public AuthService(UserManager<User> userManager, RoleManager<Role> roleManager,
        ApplicationDbContext context, IConfiguration conf, IUrlProvider urlProvider, IEmailQueue emailQueue,IEmailSender emailSender, ICurrentUserService currentUser)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _conf = conf;
        _urlProvider = urlProvider;
        _emailQueue = emailQueue;
        _currentUser = currentUser;
    }
    public async Task<Result> CreateUserAsync(RegisterDto user)
    {
        var baseUrl = _urlProvider.GetBaseUrl();
        
        // Getting RoleName
        var roleName = user.UserType.ToString();
        var role = await _roleManager.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
        if(role == null) return Result.Error("Invalid user type provided.");
        var roleId = role.Id;
        
        // Creating User
        var createdUser = new User
        {
            UserName = user.Username,
            Email = user.Email,
            RoleId = roleId,
            Avatar = Path.Combine(baseUrl, "images/global/default.jpg"),
            Status = UserStatus.Active,
            DeviceToken = user.DeviceToken
        };
        
        var result = await _userManager.CreateAsync(createdUser, user.Password);
        if (!result.Succeeded) 
            return Result.Error(result.Errors.FirstOrDefault()?.Description);
        
        await _userManager.AddToRoleAsync(createdUser, roleName);
         _emailQueue.Enqueue(async sp =>
         {
            var emailSenderService = sp.GetRequiredService<IEmailSender>();
             await emailSenderService.SendConfirmationEmailAsync(createdUser, baseUrl);
         });
         
        return Result.Success();
    }

    public async Task<Ardalis.Result.Result<TokenDto>> LoginAsync(LoginDto model)
    {
        var user = await _userManager.Users
            .Include(r => r.Role)
            .FirstOrDefaultAsync(x => x.Email == model.Email);
        
        if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
        {
            return Result.NotFound("Invalid username or password.");
        }
        
        if (!await _userManager.IsEmailConfirmedAsync(user))
        {
            return Result.Conflict("Your email is not confirmed. Please check your inbox.");
        }
        
        if (user.Status == UserStatus.PendingDeletion)
        {
            var baseUrl = _urlProvider.GetBaseUrl();
            return Result.Invalid(new ValidationError($"Account is deactivated. To reactivate, visit: {baseUrl}/UserSettings/Reactivate"));
        }
        
        var token = JwtHelper.AccessToken(user, _conf);
        
        var refreshExpire = DateTime.UtcNow.AddDays(7);
        
        var refreshToken = new RefreshTokenEntity
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = new JwtHelper().RefreshToken(),
            ExpiresOnUtc = refreshExpire
        };
        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();
        
        return Result.Success(new TokenDto 
        {
            RoleName = user.Role.Name!,
            AccessToken = token.AccessToken, 
            AccessTokenExpiresInSec = token.ExpiresIn, 
            RefreshToken = refreshToken.Token, 
            RefreshTokenExpiresDateTime = refreshExpire
        });
    }

    public async Task<Ardalis.Result.Result<TokenDto>> RefreshToken(string refreshToken)
    {
        var storedToken = await _context.RefreshTokens
            .Include(r => r.User)
            .ThenInclude(r => r.Role)
            .FirstOrDefaultAsync(x => x.Token == refreshToken);
        
        if (storedToken is null || storedToken.ExpiresOnUtc <= DateTime.UtcNow)
        {
            return Result.Unauthorized("Session expired. Please login again.");
        }

        var token = JwtHelper.AccessToken(storedToken.User, _conf);
        storedToken.Token = new JwtHelper().RefreshToken();
        var refreshExpire = DateTime.UtcNow.AddDays(7);
        storedToken.ExpiresOnUtc = refreshExpire;

        await _context.SaveChangesAsync();
        return Ardalis.Result.Result<TokenDto>.Success(new TokenDto
        {
            RoleName = storedToken.User.Role.Name!,
            AccessToken = token.AccessToken,
            AccessTokenExpiresInSec = token.ExpiresIn,
            RefreshToken = storedToken.Token,
            RefreshTokenExpiresDateTime = refreshExpire
        });
    }

    // طلب نسيت كلمة المرور إلى الايميل
    public async Task<Result> ForgetPasswordAsync(ForgetPasswordDto model)
    {
        var baseUrl = _urlProvider.GetBaseUrl();
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null) 
        {
            return Result.Success(); 
        }
        
        _emailQueue.Enqueue(async sp =>
        {
            var emailSenderService = sp.GetRequiredService<IEmailSender>();
            await emailSenderService.SendForgotPasswordEmailAsync(user, baseUrl);
        });
    
        return Result.Success();
    }
    // إعادة تعين كلمة المرور من الطلب بالايميل.
    public async Task<Result> ResetPasswordAsync(PasswordResetDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email!);

        if (user == null)
        {
            return Result.NotFound("The user account associated with this email was not found.");
        }

        var result = await _userManager.ResetPasswordAsync(user, model.Token!, model.Password!);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => new ValidationError(e.Description)).ToList();
            return Result.Invalid(errors);
        }

        return Result.Success();
    }

    public async Task<Ardalis.Result.Result<bool>> IsEmailVerified(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if(user == null) return Result.NotFound("The user account associated with this email was not found.");
        
        var result = await _userManager.IsEmailConfirmedAsync(user);
        return Ardalis.Result.Result<bool>.Success(result);
    }
    public async Task<Result> EmailConfirm(string email, string token)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return Result.NotFound("The user account associated with this email was not found.");
        
        if (user.EmailConfirmed)
            return Result.Success();
        
        var result = await _userManager.ConfirmEmailAsync(user, token);
    
        if (!result.Succeeded)
        {
            return Result.Invalid(new ValidationError("The confirmation link is invalid or has expired."));
        }
        return Result.Success();
    }

    public async Task<Result> ResendEmailConfirmation(string email)
    {
        var baseUrl = _urlProvider.GetBaseUrl();
        var user = await _userManager.FindByEmailAsync(email);
  
        if (user == null) 
            return Result.Success(); 

        if (user.EmailConfirmed)
        {
            return Result.Conflict("This account is already verified.");
        }
        
        _emailQueue.Enqueue(async sp =>
        {
            var emailSenderService = sp.GetRequiredService<IEmailSender>();
            await emailSenderService.SendConfirmationEmailAsync(user, baseUrl);
        });
        return Result.Success();
    }

    public async Task<Result> Logout()
    {
        var user = await _currentUser.GetUserAsync();

        var data = _context.RefreshTokens.Where(x => x.UserId == user!.Id);

        _context.RefreshTokens.RemoveRange(data);
        return Result.NoContent();
    }
}