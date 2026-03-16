using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.CategoryDTOs;
using Application_Layer.Services;
using Application_Layer.Services.Impl;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Common;

namespace WebAPI.Controllers.Admin
{
 
    public class CategoryController : AppControllerBase
    {
        public readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [Authorize(Roles = "Admin")]

        [HttpGet(Routing.Categories.GetAll)]
        public async Task<IActionResult> GetCategories([FromQuery] string? search)
        {
            var result = await _categoryService.GetCategoryAllAsync(search);
            return Response(result);
        }

        [Authorize(Roles = "Admin")]

        [HttpPost(Routing.Categories.GetById)]
        public async Task<IActionResult> GetCategories( int id )
        {
            var result = await _categoryService.GetCategory(id);
            return Response(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost(Routing.Categories.Create)]
        public async Task<IActionResult> Create([FromForm] CreateCategoryDto dto)
        {
            var result = await _categoryService.CreateCategory(dto);
            return Response(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut(Routing.Categories.Update)]

        public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
        {
            var result = await _categoryService.UpdateCategory(id, dto);
            return Response(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete(Routing.Categories.Delete)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _categoryService.DeleteCategory(id);
            return Response(result);
        }
    }
}
