using Domain_Layer.Entities;
using Domain_Layer.Enums;

namespace Application_Layer.Models.SendDTO.PlaceController;

public record PlaceDto
{
    public string Name { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public PlaceType Type { get; set; }
    public string? Address { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public double Score { get; set; }
    public DateTime CreatedAt { get; set; }
}