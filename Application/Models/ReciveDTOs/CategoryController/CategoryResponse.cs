using Application_Layer.Models.ReciveDTOs.CategoryController;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.CategoryDTOs
{
    public class CategoryResponse
    {
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryIcon { get; set; } = string.Empty;
        public List<SupCategoryResponseDto>? SubCategory { get; set; }

    }
}
