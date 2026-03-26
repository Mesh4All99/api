using Application_Layer.Extentions;
using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Common;

[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    
    [HttpPost(Routing.Authentication.Register)]
    public async Task<Ardalis.Result.Result<IdentityResult>> CreateUser([FromBody] RegisterDto user)
    {
        var result = await authService.CreateUserAsync(user);
        return result.ToActionResultController(this);
    }
    

    [HttpPost(Routing.Authentication.Login)]
    public async Task<Ardalis.Result.Result<TokenDto>> Login([FromBody] LoginDto userModel)
    {
        var result =  await authService.LoginAsync(userModel);
        return result.ToActionResultController(this);
    }
    
    [HttpPost(Routing.Authentication.RefreshToken)]
    public async Task<Ardalis.Result.Result<TokenDto>> RefreshToken(string refreshToken)
    {
        var result = await authService.RefreshToken(refreshToken);
        return result.ToActionResultController(this);
    }
    
    [HttpPost(Routing.Authentication.ForgetPassword)]
    public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto model)
    {
        var result = await authService.ForgetPasswordAsync(model);
        return result.ToActionResultController(this);
    }

    [HttpPost(Routing.Authentication.ResetPassword)]
    public async Task<IActionResult> ResetPassword([FromBody]PasswordResetDto model)
    {
        var result = await authService.ResetPasswordAsync(model);
        return result.ToActionResultController(this);
    }

    [HttpPost(Routing.Authentication.IsEmailVerified)]
    public async Task<Ardalis.Result.Result<bool>> IsEmailVerified(string email)
    {
        var result = await authService.IsEmailVerified(email);
        return result.ToActionResultController(this);
    }

    [HttpGet(Routing.Authentication.EmailVerified)]
    public async Task<IActionResult> EmailConfirm(string email, string token)
    {
        var result = await authService.EmailConfirm(email, token);
        return  result.ToActionResultController(this);
    }

    [HttpGet("ResendEmailConfirmation")]
    public async Task<IActionResult> ResendEmailConfirmation(string email)
    {
        var result = await authService.ResendEmailConfirmation(email);
        return  result.ToActionResultController(this);
    }
}
