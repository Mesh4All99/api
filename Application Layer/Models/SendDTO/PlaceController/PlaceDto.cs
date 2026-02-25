using System.ComponentModel.DataAnnotations;
using Domain_Layer.Entities;
using Domain_Layer.Enums;

namespace Application_Layer.Models.SendDTO.PlaceController;

public record PlaceDto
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