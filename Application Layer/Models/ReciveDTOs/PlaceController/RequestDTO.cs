namespace Application_Layer.Models.ReciveDTOs.PlaceController;

public enum SortingOptions
{
    LowestRating = 1, 
    MostReviewed = 2,
    LeastReviewed = 3,
    Newest = 4,
    Earliest = 5
}

public record CategoriesPageRequest
{
    public string CategoryName { get; set; } = null!;
    public string? SubCategoryName { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public SortingOptions? SortingOptions { get; set; } = null;
}