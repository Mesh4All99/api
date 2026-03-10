using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Microsoft.AspNetCore.Identity;

namespace Application_Layer.Services;

public interface IAuthService
{
    Task<ApiResult<IdentityResult>> CreateUserAsync(RegisterDTO user);
    public Task<ApiResult<TokenDto>> LoginAsync(LoginDto model);
    public Task<ApiResult<TokenDto>> RefreshToken(string refreshToken);
    public Task<ApiResult<string>> ForgetPasswordAsync(ForgetPasswordDto model);
    public Task<ApiResult<IdentityResult>> ResetPasswordAsync(PasswordResetDto model);
    public Task<ApiResult<bool>> IsEmailVerified(isEmailVerifiedDto model);
    public Task<ApiResult<IdentityResult>> EmailConfirm(string email, string token);
    public Task<ApiResult<string>> ResendEmailConfirmation(string email);
}