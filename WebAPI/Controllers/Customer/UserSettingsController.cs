
using Application_Layer.Services.IdentityAndAccess;

namespace WebAPI.Controllers.Customer;

[ApiController]
public class UserSettingsController(IUserSettingsService userSettingsService) : MyBaseController
{
    [HttpPost(Routing.CustomerSettings.ChangePassword)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
    {
        var result = await userSettingsService.ChangePasswordAsync(model);
        return HandleResult(result);
        
    }

    [HttpPost(Routing.CustomerSettings.ChangeProfile)]
    public async Task<IActionResult> ChangeProfile(UserProfileChangeDto model)
    {
        var result = await userSettingsService.ChangeProfile(model);
        return HandleResult(result);
    }

    [HttpPost(Routing.CustomerSettings.ChangeAvatar)]
    [RequestSizeLimit(1024 * 1024)]
    public async Task<IActionResult> ChangeAvatar(IFormFile file)
    {
        var result = await userSettingsService.ChangeAvatar(file);
        return HandleResult(result);
    }

    [HttpGet(Routing.CustomerSettings.Deactivate)]
    [TranslateResultToActionResult]
    public async Task<IActionResult> Deactivate()
    {
        var result = await userSettingsService.Deactivate();
        return HandleResult(result);
    }
    [HttpGet(Routing.CustomerSettings.Reactivate)]
    [TranslateResultToActionResult]
    public async Task<IActionResult> Reactivate(string email)
    {
        var result = await userSettingsService.Reactivate(email);
        return HandleResult(result);
    }
}
