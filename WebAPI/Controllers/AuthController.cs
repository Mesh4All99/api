using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpPost("/Register")]
    public async Task<Result<IdentityResult>> CreateUser([FromBody] RegisterDto user)
    {
        return await authService.CreateUserAsync(user);
    }

    [TranslateResultToActionResult]
    [HttpPost("/Login")]
    public async Task<Result<TokenDto>> Login([FromBody] LoginDto userModel)
    {
        return await authService.LoginAsync(userModel);
        
    }
    
    [TranslateResultToActionResult]
    [HttpPost("RefreshToken")]
    public async Task<Result<TokenDto>> RefreshToken(string refreshToken)
    {
        return await authService.RefreshToken(refreshToken);
    }
    
    [TranslateResultToActionResult]
    [HttpPost("ForgetPassword")]
    public async Task<Result> ForgetPassword([FromBody] ForgetPasswordDto model)
    {
        return await authService.ForgetPasswordAsync(model);
    }

    [TranslateResultToActionResult]
    [HttpPost("ResetPassword")]
    public async Task<Result> ResetPassword([FromBody]PasswordResetDto model)
    {
        return await authService.ResetPasswordAsync(model);
    }

    [TranslateResultToActionResult]
    [HttpPost("IsEmailVerified")]
    public async Task<Result<bool>> IsEmailVerified(string email)
    {
        return await authService.IsEmailVerified(email);
    }

    [TranslateResultToActionResult]
    [HttpGet("EmailConfirm")]
    public async Task<Result> EmailConfirm(string email, string token)
    {
        return await authService.EmailConfirm(email, token);
    }

    [TranslateResultToActionResult]
    [HttpGet("ResendEmailConfirmation")]
    public async Task<Result> ResendEmailConfirmation(string email)
    {
        return await authService.ResendEmailConfirmation(email);
    }
}