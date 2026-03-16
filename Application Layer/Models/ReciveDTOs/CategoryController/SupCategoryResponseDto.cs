using Application_Layer.Models.ReciveDTOs.StoreDTOs;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.CategoryController
{
    public class SupCategoryResponseDto
    {

        public int SupCategoryID{ get; set; }
        public string SupCategoryName { get; set; }=string.Empty;

    }
}
