using Application_Layer.Models.ReciveDTOs.UsersettingsController;
using Application_Layer.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.UI.V4.Pages.Account.Manage.Internal;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class UserSettingsController : ControllerBase
{
    private readonly IUserSettingsService _userSettingsService;

    public UserSettingsController(IUserSettingsService userSettingsService)
    {
        _userSettingsService = userSettingsService;
    }

    [HttpPost("ChangePassword")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
    {
        var result = await _userSettingsService.ChangePasswordAsync(model);
        if (!result.Succeeded)
        {
            return BadRequest(result);
        }
        return NoContent();
    }

    [HttpPost("ChangeProfile")]
    public async Task<IActionResult> ChangeProfile(UserProfileChangeDto model)
    {
        var result = await _userSettingsService.ChangeProfile(model);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        return NoContent();
    }

    [HttpPost("ChangeAvatar")]
    [RequestSizeLimit(1024 * 1024)]
    public async Task<IActionResult> ChangeAvatar(IFormFile file)
    {
        long maxFileSize = 1 * 1024 * 1024;

        if (file.Length > maxFileSize)
        {
            return BadRequest("حجم الملف يتجاوز الحد المسموح به (1 ميجابايت).");
        }
        
        var result = await _userSettingsService.ChangeAvatar(file);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        return NoContent();
    }

    [HttpGet("Deactivate")]
    public async Task<IActionResult> Deactivate()
    {
        var result = await _userSettingsService.Deactivate();
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }
    [HttpGet("Reactivate")]
    public async Task<IActionResult> Reactivate(string email)
    {
        var result = await _userSettingsService.Reactivate(email);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }
}