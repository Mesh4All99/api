using Domain_Layer.Entities;
using Microsoft.AspNetCore.Http;

namespace Application_Layer.Models.ReciveDTOs.CategoryDTOs
{
    public class CreateCategoryDto
    {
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
