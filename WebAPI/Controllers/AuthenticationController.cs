using Application_Layer.Models.ReciveDTOs;
using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Application_Layer.Services;
using Microsoft.AspNetCore.Mvc;
using N_Tier.Application.Common.Email;
using N_Tier.Application.Services;
using N_Tier.Application.Templates;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthenticationController(IAuthService authService) : ControllerBase
{
    [HttpPost("Register")]
    public async Task<IActionResult> CreateUser([FromBody] RegisterDTO user)
    {
        var result = await authService.CreateUserAsync(user);
        if (!result.Succeeded) return BadRequest(result.Errors.Select(s => s.Description));
        return StatusCode(201);
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginDto userModel)
    {
        var  result = await authService.LoginAsync(userModel);
        if (!result.IsSuccess)
        {
            return Unauthorized(new
            {
                Message = result.ErrorMessage
            });
        }
        return Ok(new
        {
            result.Token?.AccessToken,
            result?.Token?.RefreshToken
        });
    }

    [HttpPost("RefreshToken")]
    public async Task<IActionResult> RefreshToken(string refreshToken)
    {
        var result = await authService.RefreshToken(refreshToken);
        if (!result.IsSuccess)
        {
            return BadRequest(new
            {
                Error = result.ErrorMessage
            });
        }
        return Ok(new
        {
            result.Token?.AccessToken,
            result.Token?.RefreshToken
        });
    }

    [HttpPost("ForgetPassword")]
    public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto model)
    {
        var result = await authService.ForgetPasswordAsync(model);
        if (!result.IsSuccess)
        {
            return BadRequest(new
            {
                Error = result.ErrorMessage
            });
        }
        return Ok();
    }

    [HttpPost("ResetPassword")]
    public async Task<IActionResult> ResetPassword([FromBody]PasswordResetDto model)
    {
        var result = await authService.ResetPasswordAsync(model);
        if (!result.IsSuccess)
        {
            return BadRequest(new
            {
                Error = result.ErrorMessage
            });
        }
        return Ok();
    }

    [HttpPost("IsEmailVerified")]
    public async Task<IActionResult> IsEmailVerified(isEmailVerifiedDto model)
    {
        var result = await authService.isEmailVerified(model);
        return Ok(result);
    }

    [HttpGet("EmailConfirm")]
    public async Task<IActionResult> EmailConfirm(string email, string token)
    {
        var result = await authService.EmailConfirm(email, token);
        if (!result.IsSuccess)
        {
            return BadRequest(result.ErrorMessage);
        }
        return Ok();
    }
}