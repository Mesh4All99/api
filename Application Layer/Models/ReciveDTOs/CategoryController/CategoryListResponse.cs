using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.CategoryDTOs
{
    public class CategoryListResponse
    {
        public List<CategoryResponse> categories { get; set; } = new List<CategoryResponse>();
        public int totalCount { get; set; }
    }
}
