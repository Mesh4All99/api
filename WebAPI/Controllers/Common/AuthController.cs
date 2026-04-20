
using Application_Layer.Services.IdentityAndAccess;

namespace WebAPI.Controllers.Common;

public class AuthController(IAuthService authService) : MyBaseController
{
    [HttpPost(Routing.Authentication.Register)]
    public async Task<IActionResult> CreateUser([FromBody] RegisterDto user)
    {
        var result = await authService.CreateUserAsync(user);

        return HandleResult(result);
    }
    

    [HttpPost(Routing.Authentication.Login)]
    public async Task<Result<TokenDto>> Login([FromBody] LoginDto userModel)
    {
        return await authService.LoginAsync(userModel);
        
    }
    
    [HttpPost(Routing.Authentication.RefreshToken)]
    public async Task<Result<TokenDto>> RefreshToken([FromBody] string refreshToken)
    {
        return await authService.RefreshToken(refreshToken);
    }
    
    [HttpPost(Routing.Authentication.ForgetPassword)]
    public async Task<Result> ForgetPassword([FromBody] ForgetPasswordDto model)
    {
        return await authService.ForgetPasswordAsync(model);
    }

    [HttpPost(Routing.Authentication.ResetPassword)]
    public async Task<Result> ResetPassword([FromBody]PasswordResetDto model)
    {
        return await authService.ResetPasswordAsync(model);
    }

    [HttpPost(Routing.Authentication.IsEmailVerified)]
    public async Task<Result<bool>> IsEmailVerified(string email)
    {
        return await authService.IsEmailVerified(email);
    }

    [HttpGet(Routing.Authentication.EmailConfirm)]
    public async Task<Result> EmailConfirm(string email, string token)
    {
        return await authService.EmailConfirm(email, token);
    }

    [HttpGet(Routing.Authentication.ResendEmailConfirmation)]
    public async Task<Result> ResendEmailConfirmation(string email)
    {
        return await authService.ResendEmailConfirmation(email);
    }
    [HttpGet(Routing.Authentication.Logout)]
    [Authorize]
    public async Task<Result> Logout()
    {
        return await authService.Logout();
    }
}
