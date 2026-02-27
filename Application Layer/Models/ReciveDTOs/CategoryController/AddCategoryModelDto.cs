using System.ComponentModel.DataAnnotations;
using Domain_Layer.Entities;

namespace Application_Layer.Models.ReciveDTOs.CategoryController;

public record AddCategoryModelDto
{
    [Required(ErrorMessage = "الرجاء إدخال اسم الصنف.")]
    public string CategoryName { get; set; } = null!;
}