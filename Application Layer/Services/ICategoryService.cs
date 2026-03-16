using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.CategoryDTOs;
using Ardalis.Result;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services
{
    public interface ICategoryService
    {
        Task<Ardalis.Result.Result<CategoryListResponse>> GetCategoryAllAsync(string? search);
        Task<Ardalis.Result.Result<CategoryResponse>> GetCategory(int id);
        Task<Ardalis.Result.Result<string>> DeleteCategory(int id);
         Task<Ardalis.Result.Result<UpdateCategoryDto>> UpdateCategory(int id, UpdateCategoryDto dto);
         Task<Ardalis.Result.Result<CreateCategoryDto>> CreateCategory(CreateCategoryDto dto);





    }
}
