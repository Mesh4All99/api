using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.SendDTO.CategoryController;

namespace Application_Layer.Services;

public interface ICategoryService
{
    Task<List<SendCategoriesDto>> GetCategories();
    Task<ApiResult<SendCategoriesDto>> GetCategory(int id);
    Task<ApiResult<SendCategoriesDto>> AddCategory(AddCategoryModelDto model);
    Task<ApiResult<string>> EditCategory(int id, string newName);
    Task<ApiResult<string>> DeleteCategory(int id);
}