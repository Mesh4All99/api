using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.SendDTO.CategoryController;

namespace Application_Layer.Services;

public interface ICategoryService
{
    Task<List<SendCategoriesDto>> GetCategories();
    Task<CategoryResult> GetCategory(int id);
    Task<CategoryResult> AddCategory(AddCategoryModelDto model);
    Task<CategoryResult> EditCategory(int id, string newName);
    Task<CategoryResult> DeleteCategory(int id);
}