
namespace Application_Layer.Services;

public interface IUserSettingsService
{
    Task<Result<string>> ChangePasswordAsync(ChangePasswordDto model);
    Task<Result<string>> ChangeProfile(UserProfileChangeDto model);
    Task<Result<string>> ChangeAvatar(IFormFile model);
    Task<Result> Deactivate();
    Task<Result> Reactivate(string email);
}
