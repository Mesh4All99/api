namespace Application_Layer.Models.SendDTO;

public record TokenDto
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
}