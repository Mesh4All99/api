using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.SendDTO.CategoryController;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpGet("GetCategories")]
    public async Task<Result<List<SendCategoriesDto>>> GetAllCategories()
    {
        return await categoryService.GetCategories();
    }

    //
    [TranslateResultToActionResult]
    [HttpGet("{id:int}")]
    public async Task<Result<SendCategoriesDto>> GetCategory(int id)
    {
        return await categoryService.GetCategory(id);
    }

    [TranslateResultToActionResult]
    [Authorize(Roles = "Admin")]
    [HttpPost("AddCategory")]
    public async Task<Result<AddCategoryRequest>> AddCategory(AddCategoryRequest model)
    {
        return await categoryService.AddCategory(model);
    }

    [TranslateResultToActionResult]
    [Authorize(Roles = "Admin")]
    [HttpPut("EditCategory/{id:int}")]
    public async Task<Result<string>> EditCategory(int id, string newName)
    {
        return await categoryService.EditCategory(id, newName);
    }

    [TranslateResultToActionResult]
    [Authorize(Roles = "Admin")]
    [HttpGet("DeleteCategory{id:int}")]
    public async Task<Result<string>> DeleteCateogory(int id)
    {
        return await categoryService.DeleteCategory(id);
    }
}