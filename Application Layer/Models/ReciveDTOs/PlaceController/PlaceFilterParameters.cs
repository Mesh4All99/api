using System.ComponentModel.DataAnnotations;
using Domain_Layer.Enums;

namespace Application_Layer.Models.ReciveDTOs.PlaceController;

public enum SortingOptions
{
    HighestRating = 1, 
    MostReviewed = 2, 
    Newest = 3
}

public record PlaceFilterParameters
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    [Required(ErrorMessage = "الرجاء إدخال النوع")]
    public string CategoryName { get; set; } = null!; // Food&Drinks, Lodging & Hospitality,

    public string? SubCategoryName { get; set; } // Restaurants, Coffee Shops & Hotel,
    public List<SortingOptions?> SortingOptions { get; } = new();
}