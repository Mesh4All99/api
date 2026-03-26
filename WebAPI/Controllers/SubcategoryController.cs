using Application_Layer.Extentions;
using Application_Layer.Models.ReciveDTOs.SubcategoryController;
using Application_Layer.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class SubcategoryController(ISubCategoryService service) : ControllerBase
{
    [HttpGet("AllCategoriesAndSubCategories")]
    public async Task<IActionResult> GetAllCategoriesWithSubCategories(int pageNumber = 1, int pageSize = 10)
    {
        var result = await service.GetAllCategoriesWithSubCategories(pageNumber, pageSize);
        return result.ToActionResultController(this);
    }

    [HttpGet("{categoryId}")]
    public async Task<IActionResult> GetSubCategories(int categoryId, int pageNumber = 1, int pageSize = 10)
    {
        var result = await service.GetSubCategories(categoryId, pageNumber, pageSize);
        return result.ToActionResultController(this);
    }

    [HttpPost("AddSubCategory")]
    public async Task<IActionResult> AddSubCategory(AddSubCategoryRequest request)
    {
        var result = await service.AddSubCategory(request);
        return result.ToActionResultController(this);
    }

    [HttpPatch("UpdateSubCategory")]
    public async Task<IActionResult> UpdateSubcategory(int subCategoryId, int categoryId, string? newName)
    {
        var result = await service.UpdateSubCategory(subCategoryId, categoryId, newName);
        return result.ToActionResultController(this);
    }

    [HttpDelete("{subCategoryId}")]
    public async Task<IActionResult> DeleteSubcategory(int subCategoryId)
    {
        var result = await service.DeleteSubCategory(subCategoryId);
        return result.ToActionResultController(this);
    }
}