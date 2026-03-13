using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.CategoryDTOs;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services
{
    public interface ICategoryService
    {
        Task<ApiResponse<CategoryListResponse>> GetCategoryAllAsync(string? search);
        Task<ApiResponse<CategoryResponse>> GetCategory(int id);
        Task<ApiResponse<string>> DeleteCategory(int id);
         Task<ApiResponse<UpdateCategoryDto>> UpdateCategory(int id, UpdateCategoryDto dto);
         Task<ApiResponse<CreateCategoryDto>> CreateCategory(CreateCategoryDto dto);





    }
}
