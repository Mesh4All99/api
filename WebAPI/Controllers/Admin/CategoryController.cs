using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.CategoryDTOs;
using Application_Layer.Services;
using Application_Layer.Services.Impl;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Common;

namespace WebAPI.Controllers.Admin
{
    [ApiController]

    public class CategoryController : ControllerBase
    {
        public readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        //[Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]
        [HttpGet(Routing.Categories.GetAll)]
        public async Task<Result<CategoryListResponse>> GetCategories([FromQuery] string? search)
        {
            return   await _categoryService.GetCategoryAllAsync(search);

        }

       // [Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]
        [HttpPost(Routing.Categories.GetById)]
        public async Task<Result<CategoryResponse>> GetCategories( int id )
        {
            return  await _categoryService.GetCategory(id);
        }
        [TranslateResultToActionResult]
        //[Authorize(Roles = "Admin")]
        [HttpPost(Routing.Categories.Create)]
        public async Task<Result<CreateCategoryDto>> Create([FromForm] CreateCategoryDto dto)
        {
            return await _categoryService.CreateCategory(dto);
        }

       // [Authorize(Roles = "Admin")]
        [HttpPut(Routing.Categories.Update)]
        [TranslateResultToActionResult]

        public async Task<Result<UpdateCategoryDto>> Update(int id, [FromBody] UpdateCategoryDto dto)
        {
            return await _categoryService.UpdateCategory(id, dto);

        }

        [TranslateResultToActionResult]
       // [Authorize(Roles = "Admin")]
        [HttpDelete(Routing.Categories.Delete)]
        public async Task<Result<string>> Delete(int id)
        {
            return await _categoryService.DeleteCategory(id);

        }
    }
}
