
namespace Application_Layer.Models.ReciveDTOs.AuthController;

public record PasswordResetDto
{
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Token { get; set; } = null!;
}
