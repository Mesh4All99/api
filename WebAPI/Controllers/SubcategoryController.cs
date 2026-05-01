
using Application_Layer.Services.CatalogAndClassifications;

namespace WebAPI.Controllers;

[ApiController]
public class SubcategoryController(ISubCategoryService service) : MyBaseController
{
    [HttpGet(Routing.Subcategories.GetAllWithCategories)]
    public async Task<IActionResult> GetAllCategoriesWithSubCategories(int pageNumber = 1, int pageSize = 10)
    {
        var result = await service.GetAllCategoriesWithSubCategories(pageNumber, pageSize);
        return HandleResult(result);
        
    }
    
    [HttpGet(Routing.Subcategories.GetByCategoryId)]
    public async Task<IActionResult> GetSubCategories(int categoryId,  int pageNumber = 1, int pageSize = 10)
    {
        var result = await service.GetSubCategories(categoryId,  pageNumber, pageSize);
        return HandleResult(result);
    }

    [HttpPost(Routing.Subcategories.Create)]
    public async Task<IActionResult> AddSubCategory(AddSubCategoryRequest request)
    {
        var result = await service.AddSubCategory(request);
        return HandleResult(result);
    }

    [HttpPatch(Routing.Subcategories.Update)]
    public async Task<IActionResult> UpdateSubcategory(int subCategoryId,int categoryId, string? newName)
    {
        var result = await service.UpdateSubCategory(subCategoryId, categoryId, newName);
        return HandleResult(result);
    }

    [HttpDelete(Routing.Subcategories.Delete)]
    public async Task<IActionResult> DeleteSubcategory(int subCategoryId)
    {
        var result = await service.DeleteSubCategory(subCategoryId);
        return HandleResult(result);
    }
}
