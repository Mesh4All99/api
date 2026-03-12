using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.SendDTO.CategoryController;
using Ardalis.Result;

namespace Application_Layer.Services;

public interface ICategoryService
{
    Task<Result<List<SendCategoriesDto>>> GetCategories();
    Task<Result<SendCategoriesDto>> GetCategory(int id);
    Task<Result<AddCategoryRequest>> AddCategory(AddCategoryRequest model);
    Task<Result<string>> EditCategory(int id, string newName);
    Task<Result<string>> DeleteCategory(int id);
}