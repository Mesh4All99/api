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
        return Ok(result);
    }
    
    [HttpGet("{categoryId}")]
    public async Task<IActionResult> GetSubCategories(int categoryId,  int pageNumber = 1, int pageSize = 10)
    {
        var result = await service.GetSubCategories(categoryId,  pageNumber, pageSize);
        if(!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result);
    }

    [HttpPost("AddSubCategory")]
    public async Task<IActionResult> AddSubCategory(AddSubCategoryRequest request)
    {
        var result = await service.AddSubCategory(request);
        if(!result.Succeeded) return BadRequest(result.Errors);
        return StatusCode(201, result.Result.SubCategoryName);
    }

    [HttpPatch("UpdateSubCategory")]
    public async Task<IActionResult> UpdateSubcategory(int subCategoryId,int categoryId, string? newName)
    {
        var result = await service.UpdateSubCategory(subCategoryId, categoryId, newName);
        if(!result.Succeeded) return BadRequest(result.Errors);
        return StatusCode(201, result.Result.SubCategoryName);
    }

    [HttpDelete("{subCategoryId}")]
    public async Task<IActionResult> DeleteSubcategory(int subCategoryId)
    {
        var result = await service.DeleteSubCategory(subCategoryId);
        if(!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }
}