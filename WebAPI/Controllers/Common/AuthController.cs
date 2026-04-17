
namespace WebAPI.Controllers.Common;

[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    
    [TranslateResultToActionResult]
    [HttpPost(Routing.Authentication.Register)]
    public async Task<Ardalis.Result.Result<IdentityResult>> CreateUser([FromBody] RegisterDto user)
    {
        return await authService.CreateUserAsync(user);
    }
    

    [TranslateResultToActionResult]
    [HttpPost(Routing.Authentication.Login)]
    public async Task<Ardalis.Result.Result<TokenDto>> Login([FromBody] LoginDto userModel)
    {
        return await authService.LoginAsync(userModel);
        
    }
    
    [TranslateResultToActionResult]
    [HttpPost(Routing.Authentication.RefreshToken)]
    public async Task<Ardalis.Result.Result<TokenDto>> RefreshToken(string refreshToken)
    {
        return await authService.RefreshToken(refreshToken);
    }
    
    [TranslateResultToActionResult]
    [HttpPost(Routing.Authentication.ForgetPassword)]
    public async Task<Result> ForgetPassword([FromBody] ForgetPasswordDto model)
    {
        return await authService.ForgetPasswordAsync(model);
    }

    [TranslateResultToActionResult]
    [HttpPost(Routing.Authentication.ResetPassword)]
    public async Task<Result> ResetPassword([FromBody]PasswordResetDto model)
    {
        return await authService.ResetPasswordAsync(model);
    }

    [TranslateResultToActionResult]
    [HttpPost(Routing.Authentication.IsEmailVerified)]
    public async Task<Ardalis.Result.Result<bool>> IsEmailVerified(string email)
    {
        return await authService.IsEmailVerified(email);
    }

    [TranslateResultToActionResult]
    [HttpGet(Routing.Authentication.EmailVerified)]
    public async Task<Result> EmailConfirm(string email, string token)
    {
        return await authService.EmailConfirm(email, token);
    }

    [TranslateResultToActionResult]
    [HttpGet(Routing.Authentication.ResendEmailConfirmation)]
    public async Task<Result> ResendEmailConfirmation(string email)
    {
        return await authService.ResendEmailConfirmation(email);
    }
    [TranslateResultToActionResult]
    [HttpGet(Routing.Authentication.Logout)]
    [Authorize]
    public async Task<Result> Logout()
    {
        return await authService.Logout();
    }
}
