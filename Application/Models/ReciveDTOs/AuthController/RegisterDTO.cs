
namespace Application_Layer.Models.ReciveDTOs.AuthController;

public record RegisterDto
{
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = null!;
    public UserType UserType { get; set; }
    public string DeviceToken { get; set; } = null!;
}
