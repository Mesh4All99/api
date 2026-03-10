using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.UsersettingsController;
using Application_Layer.Models.SendDTO;
using Microsoft.AspNetCore.Http;

namespace Application_Layer.Services;

public interface IUserSettingsService
{
    Task<ApiResult<string>> ChangePasswordAsync(ChangePasswordDto model);
    Task<ApiResult<string>> ChangeProfile(UserProfileChangeDto model);
    Task<ApiResult<string>> ChangeAvatar(IFormFile model);
    Task<ApiResult<string>> Deactivate();
    Task<ApiResult<string>> Reactivate(string email);
}