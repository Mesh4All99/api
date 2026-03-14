namespace Application_Layer.Models.ReciveDTOs.SubcategoryController;

public record UpdateSubCategoryRequest
{
    public string? SubCategoryName { get; set; }
    public int CategoryId { get; set; }
}