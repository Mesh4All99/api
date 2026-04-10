using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Ardalis.Result;

namespace Application_Layer.Services;

public interface IAuthService
{
    Task<Result> CreateUserAsync(RegisterDto user);
    public Task<Result<TokenDto>> LoginAsync(LoginDto model);
    public Task<Result<TokenDto>> RefreshToken(string refreshToken);
    public Task<Result> ForgetPasswordAsync(ForgetPasswordDto model);
    public Task<Result> ResetPasswordAsync(PasswordResetDto model);
    public Task<Result<bool>> IsEmailVerified(string email);
    public Task<Result> EmailConfirm(string email, string token);
    public Task<Result> ResendEmailConfirmation(string email);
    Task<Result<TokenDto>> LoginAsync(LoginDto model);
    Task<Result<TokenDto>> RefreshToken(string refreshToken);
    Task<Result> ForgetPasswordAsync(ForgetPasswordDto model);
    Task<Result> ResetPasswordAsync(PasswordResetDto model);
    Task<Result<bool>> IsEmailVerified(string email);
    Task<Result> EmailConfirm(string email, string token);
    Task<Result> ResendEmailConfirmation(string email);
    Task<Result> Logout();
}