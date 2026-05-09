
using Application_Layer.Models.SendDTO.CategoryController;

namespace Application_Layer.Models.ReciveDTOs.CategoryDTOs
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "اسم القسم مطلوب")]
        [MaxLength(150, ErrorMessage = "اسم القسم لا يمكن أن يتجاوز 150 حرفاً")]
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryIcon { get; set; } 
        public List<SupCategoryCreate> SupCategory { get; set; } = new List<SupCategoryCreate>();

        public static Category ToEntity(CreateCategoryDto dto)
        {
            return new Category
            {
                CategoryName = dto.CategoryName,
                CategoryIcon = dto.CategoryIcon,
               
            };
        }



    }
}
