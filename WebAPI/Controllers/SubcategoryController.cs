using Application_Layer.Models.ReciveDTOs.SubcategoryController;
using Application_Layer.Models.SendDTO.subcategory;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class SubcategoryController(ISubCategoryService service) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpGet("AllCategoriesAndSubCategories")]
    public async Task<Result<List<CategorySubCategoryResponse>>> GetAllCategoriesWithSubCategories(int pageNumber = 1, int pageSize = 10)
    {
        return await service.GetAllCategoriesWithSubCategories(pageNumber, pageSize);
        
    }
    
    [TranslateResultToActionResult]
    [HttpGet("{categoryId}")]
    public async Task<Result<List<SubCategoryResponse>>> GetSubCategories(int categoryId,  int pageNumber = 1, int pageSize = 10)
    {
        return await service.GetSubCategories(categoryId,  pageNumber, pageSize);
        
    }

    [TranslateResultToActionResult]
    [HttpPost("AddSubCategory")]
    public async Task<Result<AddSubCategoryRequest>> AddSubCategory(AddSubCategoryRequest request)
    {
        return await service.AddSubCategory(request);
    }

    [TranslateResultToActionResult]
    [HttpPatch("UpdateSubCategory")]
    public async Task<Result<UpdateSubCategoryRequest>> UpdateSubcategory(int subCategoryId,int categoryId, string? newName)
    {
        return await service.UpdateSubCategory(subCategoryId, categoryId, newName);
    }

    [TranslateResultToActionResult]
    [HttpDelete("{subCategoryId}")]
    public async Task<Result> DeleteSubcategory(int subCategoryId)
    {
        return await service.DeleteSubCategory(subCategoryId);
    }
}