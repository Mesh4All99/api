
using Application_Layer.Services.CommunicationsAndNotifications;
using Application_Layer.Services.InfrastructureAndUtilities;
using Ardalis.Result.FluentValidation;
using FluentValidation;

namespace Application_Layer.Services.IdentityAndAccess;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _conf;
    private readonly IUrlProvider _urlProvider;
    private readonly IEmailQueue _emailQueue;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<RegisterDto> _registerValidator;
    private readonly IValidator<LoginDto> _loginValidator;
    private readonly IValidator<ForgetPasswordDto> _forgetPasswordValidator;
    private readonly IValidator<PasswordResetDto> _passwordResetValidator;

    public AuthService(UserManager<User> userManager, RoleManager<Role> roleManager,
        ApplicationDbContext context, IConfiguration conf, IUrlProvider urlProvider, IEmailQueue emailQueue, ICurrentUserService currentUser, IValidator<RegisterDto> registerValidator, IValidator<LoginDto> loginValidator, IValidator<ForgetPasswordDto> forgetPasswordValidator, IValidator<PasswordResetDto> passwordResetValidator)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _conf = conf;
        _urlProvider = urlProvider;
        _emailQueue = emailQueue;
        _currentUser = currentUser;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _forgetPasswordValidator = forgetPasswordValidator;
        _passwordResetValidator = passwordResetValidator;
    }

    public async Task<Result> CreateUserAsync(RegisterDto user)
    {
        var identityErrors = new List<IdentityError>();

        var validationResult = await _registerValidator.ValidateAsync(user);
        if (!validationResult.IsValid)
        {
            identityErrors.AddRange(validationResult.Errors.Select(x => new IdentityError
                { Code = x.ErrorCode, Description = x.ErrorMessage }));
        }

        var baseUrl = _urlProvider.GetBaseUrl();

        // Getting RoleName
        var roleName = user.UserType.ToString();
        var role = await _roleManager.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
        if (role == null) return Result.NotFound("لم يتم إجاد الدور المطلوب");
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
        {
            identityErrors.AddRange(result.Errors);
        }

        if (identityErrors.Any())
        {
            var validationErrors = identityErrors.Select(e => new ValidationError
            {
                Identifier = e.Code,
                ErrorMessage = e.Description
            }).ToList();

            return Result.Invalid(validationErrors); // إرجاع جميع الأخطاء دفعة واحدة
        }

        await _userManager.AddToRoleAsync(createdUser, roleName);
        _emailQueue.Enqueue(async sp =>
        {
            var emailSenderService = sp.GetRequiredService<IEmailSender>();
            await emailSenderService.SendConfirmationEmailAsync(createdUser, baseUrl);
        });

        return Result.Success();
    }

    public async Task<Result<TokenDto>> LoginAsync(LoginDto model)
    {
        var validationResult = await _loginValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors()); 
        }
        
        var user = await _userManager.Users
            .Include(r => r.Role)
            .FirstOrDefaultAsync(x => x.Email == model.Email);
        
        if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
        {
            return Result.NotFound("اسم المستخدم او كلمة المرور غير صحيحة");
        }
        
        if (!await _userManager.IsEmailConfirmedAsync(user))
        {
            return Result.Forbidden("الرجاء قم بتفعيل البريد الألكتروني حتى تتمكن من تسجيل الدخزل");
        }
        
        if (user.Status == UserStatus.PendingDeletion)
        {
            var baseUrl = _urlProvider.GetBaseUrl();
            return Result.Forbidden($"الحساب معطل قم بزيارة الرابط التالي حتى تتمكن من إعادة تفعيل حسابك:{baseUrl}/UserSettings/reactivate?email={model.Email}");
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

    public async Task<Result<TokenDto>> RefreshToken(RefreshTokenDto model)
    {
        var storedToken = await _context.RefreshTokens
            .Include(r => r.User)
            .ThenInclude(r => r.Role)
            .FirstOrDefaultAsync(x => x.Token == model.RefreshToken);
        
        if (storedToken is null || storedToken.ExpiresOnUtc <= DateTime.UtcNow)
        {
            return Result.NotFound("لقد انتهى وقت التوكين، او تم عمل تسجيل خروج");
        }

        var token = JwtHelper.AccessToken(storedToken.User, _conf);
        storedToken.Token = new JwtHelper().RefreshToken();
        var refreshExpire = DateTime.UtcNow.AddDays(7);
        storedToken.ExpiresOnUtc = refreshExpire;

        await _context.SaveChangesAsync();
        return Result<TokenDto>.Success(new TokenDto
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
        var validationResult = await _forgetPasswordValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.Errors.Select(x => new ValidationError{Identifier = x.ErrorCode,  ErrorMessage = x.ErrorMessage}).ToList()); 
        }
        
        var baseUrl = _urlProvider.GetBaseUrl();
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return Result.NotFound("لم يتم إجاد المستخدم المطلوب");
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
        var identityErrors = new List<IdentityError>();
        var validationResult = await _passwordResetValidator.ValidateAsync(model);

        if (!validationResult.IsValid)
        {
            identityErrors.AddRange(validationResult.Errors.Select(x => new IdentityError{Code = x.ErrorCode, Description = x.ErrorMessage}));
            var validationErrors = identityErrors.Select(x => new ValidationError {Identifier = x.Code, ErrorMessage = x.Description});
            return Result.Invalid(validationErrors);
        }
        
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return Result.NotFound("لم يتم إجاد المستخدم المطلوب");
        }

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);

        if (!result.Succeeded)
        {
            identityErrors.AddRange(result.Errors);
            var validationErrors = identityErrors.Select(x => new ValidationError {Identifier = x.Code, ErrorMessage = x.Description}).ToList();
            return Result.Invalid(validationErrors);
        }
        return Result.Success();
    }

    public async Task<Result<bool>> IsEmailVerified(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if(user == null) return Result.NotFound("لم يتم إجاد المستخدم المطلوب");
        
        var result = await _userManager.IsEmailConfirmedAsync(user);
        return Result<bool>.Success(result);
    }
    public async Task<Result> EmailConfirm(string email, string token)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return Result.NotFound("لم يتم إجاد المستخدم المطلوب");
        
        if (user.EmailConfirmed)
            return Result.Success();
        
        var result = await _userManager.ConfirmEmailAsync(user, token);
    
        if (!result.Succeeded)
        {
            return Result.Invalid(new ValidationError("التوكين لم تعد صالة للأستخدام"));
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
            return Result.Conflict("هذا الحساب موثق بالفعل.");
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
