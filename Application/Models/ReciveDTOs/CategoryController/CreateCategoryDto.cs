
namespace Application_Layer.Models.ReciveDTOs.CategoryDTOs
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "اسم القسم مطلوب")]
        [MaxLength(150, ErrorMessage = "اسم القسم لا يمكن أن يتجاوز 150 حرفاً")]
        public string CategoryName { get; set; } = string.Empty;
        public IFormFile? CategoryIcon { get; set; } 
        //public string? Description { get; set; }

        public static Category ToEntity(CreateCategoryDto dto)
        {
            return new Category
            {
                CategoryName = dto.CategoryName,
            };
        }



    }
}
