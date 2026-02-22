using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs;
using Application_Layer.Models.ReciveDTOs.AuthController;
using Application_Layer.Models.SendDTO;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application_Layer.Services;

public interface IAuthService
{
    Task<IdentityResult> CreateUserAsync(RegisterDTO user);
    public Task<AuthenticationResult> LoginAsync(LoginDto model);
    public Task<AuthenticationResult> RefreshToken(string refreshToken);
    public Task<AuthenticationResult> ForgetPasswordAsync(ForgetPasswordDto model);
    public Task<AuthenticationResult> ResetPasswordAsync(PasswordResetDto model);
    public Task<bool> isEmailVerified(isEmailVerifiedDto model);
    public Task<AuthenticationResult> EmailConfirm(string email, string token);
}