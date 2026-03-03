using System.ComponentModel.DataAnnotations;
using Domain_Layer.Entities;

namespace Application_Layer.Models.SendDTO.PlaceController;

public record MainPage
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? ImageUrl { get; set; }
    [Required(ErrorMessage = "الرجاء إدخال نوع")]
    public string CategoryName { get; set; } = null!;
    public string? Address { get; set; }
    public string AverageRating { get; set; } = "0";
    public int TotalReviews { get; set; }
}
public record CategoriesPageDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public List<PlaceImage?> ImageUrl { get; set; } = new();
    public string? Address { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
}

public record DetailsOfPlaceSectionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int TotalReviews { get; set; }
    public double AvgRating { get; set; }
    public string? Description { get; set; }
    public string? WorkingDays { get; set; }
    public string? Address { get; set; }
    public List<string?> Contacts { get; set; } = [];
    public List<string?> ImgUrls { get; set; } = [];
}
public record RatesDto
{
    public OneToFiveRating OneToFiveRating { get; set; } = null!;
    public int NotesCount { get; set; }
    public List<UserRate> Rates { get; set; } = [];
    public double AverageRating { get; set; } = 0;
}

public record UserRate
{
    public string UserImage { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public sbyte Rate { get; set; } = 0; 
    public DateTime CreatedAt { get; set; }
    public string? Note { get; set; }
}

public record OneToFiveRating
{
    public int FiveStar { get; set; } = 0;
    public int FourStar { get; set; } = 0;
    public int ThreeStar { get; set; } = 0;
    public int TwoStar { get; set; } = 0;
    public int OneStar { get; set; } = 0;
}