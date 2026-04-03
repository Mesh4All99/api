using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.SubcategoryController;

public record AddSubCategoryRequest
{
    [Required(ErrorMessage = "هذا الحقل مطلوب.")]
    public string SubCategoryName { get; set; } = null!;
    public int CategoryId { get; set; }
}