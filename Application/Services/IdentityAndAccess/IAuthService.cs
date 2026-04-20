
namespace Application_Layer.Services.IdentityAndAccess;

public interface IAuthService
{
    Task<Result> CreateUserAsync(RegisterDto user);
    Task<Result<TokenDto>> LoginAsync(LoginDto model);
    Task<Result<TokenDto>> RefreshToken(RefreshTokenDto model);
    Task<Result> ForgetPasswordAsync(ForgetPasswordDto model);
    Task<Result> ResetPasswordAsync(PasswordResetDto model);
    Task<Result<bool>> IsEmailVerified(string email);
    Task<Result> EmailConfirm(string email, string token);
    Task<Result> ResendEmailConfirmation(string email);
    Task<Result> Logout();
}
