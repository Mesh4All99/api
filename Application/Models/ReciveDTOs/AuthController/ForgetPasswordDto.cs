
namespace Application_Layer.Models.ReciveDTOs.AuthController;

public record ForgetPasswordDto
{
    public string Email { get; set; } = null!;
}
