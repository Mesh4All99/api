using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.SendDTO.PlaceController;

public record MainPagePlacesDto
{
    public string Name { get; set; } = null!;
    public string? ImageUrl { get; set; }
    [Required(ErrorMessage = "الرجاء إدخال نوع")]
    public string Type { get; set; } = null!;
    public string? Address { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public double Score { get; set; }
}
public record CategoriesPageDto
{
    public string Name { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public string? Address { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
}