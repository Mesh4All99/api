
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
    public async Task<IActionResult> Login([FromBody] LoginDto userModel)
    {
        var result = await authService.LoginAsync(userModel);
        return HandleResult(result);

    }
    
    [HttpPost(Routing.Authentication.RefreshToken)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto token)
    {
        var result = await authService.RefreshToken(token);
        return HandleResult(result);
    }
    
    [HttpPost(Routing.Authentication.ForgetPassword)]
    public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto model)
    {
        var result =  await authService.ForgetPasswordAsync(model);
        return HandleResult(result);
    }

    [HttpPost(Routing.Authentication.ResetPassword)]
    public async Task<IActionResult> ResetPassword([FromBody]PasswordResetDto model)
    {
        var result = await authService.ResetPasswordAsync(model);
        return HandleResult(result);
    }

    [HttpPost(Routing.Authentication.IsEmailVerified)]
    public async Task<IActionResult> IsEmailVerified(string email)
    {
        var result = await authService.IsEmailVerified(email);
        return HandleResult(result);
    }

    [HttpGet(Routing.Authentication.EmailConfirm)]
    public async Task<IActionResult> EmailConfirm(string email, string token)
    {
        var result = await authService.EmailConfirm(email, token);
        return HandleResult(result);
    }

    [HttpGet(Routing.Authentication.ResendEmailConfirmation)]
    public async Task<IActionResult> ResendEmailConfirmation(string email)
    {
        var result = await authService.ResendEmailConfirmation(email);
        return HandleResult(result);
        
    }
    [HttpGet(Routing.Authentication.Logout)]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var result = await authService.Logout();
        return HandleResult(result);
    }
}
