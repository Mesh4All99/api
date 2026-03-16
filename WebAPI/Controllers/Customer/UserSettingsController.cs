using Application_Layer.Models.ReciveDTOs.UsersettingsController;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.UI.V4.Pages.Account.Manage.Internal;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Customer;

[ApiController]
[Route("[controller]")]
public class UserSettingsController(IUserSettingsService userSettingsService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpPost("ChangePassword")]
    public async Task<Result<string>> ChangePassword([FromBody] ChangePasswordDto model)
    {
        return await userSettingsService.ChangePasswordAsync(model);
        
    }

    [HttpPost("ChangeProfile")]
    [TranslateResultToActionResult]
    public async Task<Result<string>> ChangeProfile(UserProfileChangeDto model)
    {
        return await userSettingsService.ChangeProfile(model);
    }

    [HttpPost("ChangeAvatar")]
    [RequestSizeLimit(1024 * 1024)]
    [TranslateResultToActionResult]
    public async Task<Result<string>> ChangeAvatar(IFormFile file)
    {
        return await userSettingsService.ChangeAvatar(file);
    }

    [HttpGet("Deactivate")]
    [TranslateResultToActionResult]
    public async Task<Result> Deactivate()
    {
        return await userSettingsService.Deactivate();
    }
    [HttpGet("Reactivate")]
    [TranslateResultToActionResult]
    public async Task<Result> Reactivate(string email)
    {
        return await userSettingsService.Reactivate(email);
    }
}