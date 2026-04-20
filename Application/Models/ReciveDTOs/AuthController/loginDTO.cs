namespace Application_Layer.Models.ReciveDTOs.AuthController;

public record LoginDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
