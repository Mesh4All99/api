using Application_Layer.Models.ReciveDTOs.UsersettingsController;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Application_Layer.Helper;

namespace WebAPI.Controllers.Customer;

[ApiController]
public class UserSettingsController(IUserSettingsService userSettingsService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpPost(Routing.CustomerSettings.ChangePassword)]
    public async Task<Result<string>> ChangePassword([FromBody] ChangePasswordDto model)
    {
        return await userSettingsService.ChangePasswordAsync(model);
        
    }

    [HttpPost(Routing.CustomerSettings.ChangeProfile)]
    [TranslateResultToActionResult]
    public async Task<Result<string>> ChangeProfile(UserProfileChangeDto model)
    {
        return await userSettingsService.ChangeProfile(model);
    }

    [HttpPost(Routing.CustomerSettings.ChangeAvatar)]
    [RequestSizeLimit(1024 * 1024)]
    [TranslateResultToActionResult]
    public async Task<Result<string>> ChangeAvatar(IFormFile file)
    {
        return await userSettingsService.ChangeAvatar(file);
    }

    [HttpGet(Routing.CustomerSettings.Deactivate)]
    [TranslateResultToActionResult]
    public async Task<Result> Deactivate()
    {
        return await userSettingsService.Deactivate();
    }
    [HttpGet(Routing.CustomerSettings.Reactivate)]
    [TranslateResultToActionResult]
    public async Task<Result> Reactivate(string email)
    {
        return await userSettingsService.Reactivate(email);
    }
}