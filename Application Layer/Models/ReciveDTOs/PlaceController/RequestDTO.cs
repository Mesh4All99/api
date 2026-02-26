using System.ComponentModel.DataAnnotations;
using Domain_Layer.Enums;

namespace Application_Layer.Models.ReciveDTOs.PlaceController;

public enum SortingOptions
{
    HighestRating = 1, 
    MostReviewed = 2, 
    Newest = 3
}

public record MainPageRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? CategoryName { get; set; } // Food&Drinks, Lodging & Hospitality,
}
public record CategoriesPageRequest
{
    public int CategoryId { get; set; }
    public int? SubCategoryId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public SortingOptions? SortingOptions { get; set; }
}