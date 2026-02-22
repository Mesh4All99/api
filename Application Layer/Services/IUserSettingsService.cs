using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.UsersettingsController;
using Application_Layer.Models.SendDTO;
using Microsoft.AspNetCore.Http;

namespace Application_Layer.Services;

public interface IUserSettingsService
{
    Task<AuthenticationResult> ChangePasswordAsync(ChangePasswordDto model);
    Task<AuthenticationResult> ChangeProfile(UserProfileChangeDto model);
    Task<UploadFileResult> ChangeAvatar(IFormFile model);
}