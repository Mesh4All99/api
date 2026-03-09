using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.SubcategoryController;
using Application_Layer.Models.SendDTO.subcategory;

namespace Application_Layer.Services;

public interface ISubCategoryService
{
    Task<ApiResult<List<CategorySubCategoryResponse>>> GetAllCategoriesWithSubCategories(int pageNumber, int pageSize);
    Task<ApiResult<List<SubCategoryResponse>>> GetSubCategories(int categoryId, int pageNumber, int pageSize );
    Task<ApiResult<AddSubCategoryRequest>>  AddSubCategory(AddSubCategoryRequest request);
    Task<ApiResult<UpdateSubCategoryRequest>> UpdateSubCategory(int subCategoryId, int categoryId, string? newName);
    Task<ApiResult<string>> DeleteSubCategory(int subCategoryId);
}