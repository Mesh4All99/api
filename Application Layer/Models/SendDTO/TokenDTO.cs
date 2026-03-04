namespace Application_Layer.Models.SendDTO;

public record TokenDto
{
    public string? AccessToken { get; set; }
    public int AccessTokenExpiresInSec { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiresDateTime { get; set; }
}