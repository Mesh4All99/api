using System.Diagnostics;
using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs;
using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Application_Layer.Services;
using Microsoft.AspNetCore.Mvc;
using N_Tier.Application.Common.Email;
using N_Tier.Application.Services;
using N_Tier.Application.Templates;

namespace WebAPI.Controllers.Common;


public class AuthenticationController(IAuthService authService) : AppControllerBase
{
    [HttpPost(Routing.Authentication.Register)]
    public async Task<IActionResult> CreateUser([FromBody] RegisterDTO user)
    {
        var result = await authService.CreateUserAsync(user);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return StatusCode(201);
    }

    [HttpPost(Routing.Authentication.Login)]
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

    [HttpPost(Routing.Authentication.RefreshToken)]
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

    [HttpPost(Routing.Authentication.ForgetPassword)]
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

    [HttpPost(Routing.Authentication.ResetPassword)]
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

    [HttpPost(Routing.Authentication.IsEmailVerified)]
    public async Task<IActionResult> IsEmailVerified(isEmailVerifiedDto model)
    {
        var result = await authService.IsEmailVerified(model);
        return Ok(result);
    }

    [HttpGet(Routing.Authentication.EmailVerified)]
    public async Task<IActionResult> EmailConfirm(string email, string token)
    {
        var result = await authService.EmailConfirm(email, token);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.First());
        }
        return Ok();
    }
}