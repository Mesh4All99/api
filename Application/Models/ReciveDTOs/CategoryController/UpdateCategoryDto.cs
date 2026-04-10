using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.CategoryDTOs
{
    public class UpdateCategoryDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryIcon { get; set; } = string.Empty;

        public static Category UpdateEntity(Category category, UpdateCategoryDto dto)
        {

            category.CategoryName = dto.CategoryName;
            category.CategoryIcon = dto.CategoryIcon;
            return category;

        }
    }
}
