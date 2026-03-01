using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet("GetCategories")]
    public async Task<IActionResult> GetAllCategories()
    {
        return Ok(await categoryService.GetCategories());
    }
    //
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        var result = await categoryService.GetCategory(id);
        if (result.IsSuccess)
        {
            return Ok(result.Category);
        }
        return BadRequest(result.Message);
    }
    //
    [Authorize(Roles = "Admin")]
    [HttpPost("AddCategory")]
    public async Task<IActionResult> AddCategory(AddCategoryModelDto model)
    {
        var result =  await categoryService.AddCategory(model);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Message);
        }
        return StatusCode(201, result.Message);
    }
    //
    [Authorize(Roles = "Admin")]
    [HttpPut("EditCategory/{id:int}")]
    public async Task<IActionResult> EditCategory(int id, string newName)
    {
        var result = await categoryService.EditCategory(id, newName);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Message);
        }
        return Ok(result.Message);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("DeleteCategory{id:int}")]
    public async Task<IActionResult> DeleteCateogory(int id)
    {
        var result = await categoryService.DeleteCategory(id);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Message);
        }
        return NoContent();
    }
}