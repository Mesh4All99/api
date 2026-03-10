using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Application_Layer.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("/Register")]
    public async Task<IActionResult> CreateUser([FromBody] RegisterDTO user)
    {
        var result = await authService.CreateUserAsync(user);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return StatusCode(201);
    }

    [HttpPost("/Login")]
    public async Task<IActionResult> Login([FromBody] LoginDto userModel)
    {
        var  result = await authService.LoginAsync(userModel);
        if (!result.Succeeded)
        {
            return Unauthorized(new
            {
                Message = result.Errors
            });
        }
        return Ok(new
        {
            result.Result.AccessToken,
            result.Result.AccessTokenExpiresInSec,
            result.Result.RefreshToken,
            result.Result.RefreshTokenExpiresDateTime,
        });
    }

    [HttpPost("RefreshToken")]
    public async Task<IActionResult> RefreshToken(string refreshToken)
    {
        var result = await authService.RefreshToken(refreshToken);
        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Error = result.Errors.First()
            });
        }
        return Ok(result.Result);
    }

    [HttpPost("ForgetPassword")]
    public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto model)
    {
        var result = await authService.ForgetPasswordAsync(model);
        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Error = result.Errors.First()
            });
        }
        return Ok();
    }

    [HttpPost("ResetPassword")]
    public async Task<IActionResult> ResetPassword([FromBody]PasswordResetDto model)
    {
        var result = await authService.ResetPasswordAsync(model);
        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Error = result.Errors.First()
            });
        }
        return Ok();
    }

    [HttpPost("IsEmailVerified")]
    public async Task<IActionResult> IsEmailVerified(isEmailVerifiedDto model)
    {
        var result = await authService.IsEmailVerified(model);
        return Ok(result);
    }

    [HttpGet("EmailConfirm")]
    public async Task<IActionResult> EmailConfirm(string email, string token)
    {
        var result = await authService.EmailConfirm(email, token);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.First());
        }
        return Ok();
    }

    [HttpGet("ResendEmailConfirmation")]
    public async Task<IActionResult> ResendEmailConfirmation(string email)
    {
        var result = await authService.ResendEmailConfirmation(email);
        if(!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result.Result);
    }
}