using Application_Layer.Extentions;
using Application_Layer.Models.ReciveDTOs.UsersettingsController;
using Application_Layer.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Customer;

[ApiController]
[Route("[controller]")]
public class UserSettingsController(IUserSettingsService userSettingsService) : ControllerBase
{
    [HttpPost("ChangePassword")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
    {
        var result = await userSettingsService.ChangePasswordAsync(model);
        return result.ToActionResultController(this);
        
    }

    [HttpPost("ChangeProfile")]
    public async Task<IActionResult> ChangeProfile(UserProfileChangeDto model)
    {
        var result = await userSettingsService.ChangeProfile(model);
        return result.ToActionResultController(this);
    }

    [HttpPost("ChangeAvatar")]
    [RequestSizeLimit(1024 * 1024)]
    public async Task<IActionResult> ChangeAvatar(IFormFile file)
    {
        var result = await userSettingsService.ChangeAvatar(file);
        return result.ToActionResultController(this);
    }

    [HttpGet("Deactivate")]
    public async Task<IActionResult> Deactivate()
    {
        var result = await userSettingsService.Deactivate();
        return result.ToActionResultController(this);
    }
    [HttpGet("Reactivate")]
    public async Task<IActionResult> Reactivate(string email)
    {
        var result = await userSettingsService.Reactivate(email);
        return result.ToActionResultController(this);
    }
}