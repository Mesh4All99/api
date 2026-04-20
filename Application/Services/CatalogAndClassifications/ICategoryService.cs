
using Application_Layer.Models.SendDTO.CategoryController;

namespace Application_Layer.Services.CatalogAndClassifications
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
