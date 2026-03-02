using Application_Layer.MappingProfile;
using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.SendDTO.CategoryController;
using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class CategoryService(ApplicationDbContext context) : ICategoryService
{
    public async Task<List<SendCategoriesDto>> GetCategories()
    {
        var result = await context.Categories.AsNoTracking().Select(x => x.MapToSendAllCategoriesDto()).ToListAsync();
        return result;
    }

    public async Task<ApiResult<SendCategoriesDto>> GetCategory(int id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category == null)
        {
            return ApiResult<SendCategoriesDto>.Failure(new List<string>() { "لم يتم إجاد الصنف المطلوب" });
        }
        return ApiResult<SendCategoriesDto>.Success(category.MapToSendAllCategoriesDto());
    }

    public async Task<ApiResult<SendCategoriesDto>> AddCategory(AddCategoryModelDto model)
    {
        if (context.Categories.Any(x => x.CategoryName == model.CategoryName))
            return ApiResult<SendCategoriesDto>.Failure(new List<string>() { "الصنف موجود بالفعل" });
        context.Categories.Add(model.MapCategoryDtoToCategory());
        if (await context.SaveChangesAsync() > 0)
        {
            await context.SaveChangesAsync();
            return ApiResult<SendCategoriesDto>.Success(new SendCategoriesDto() { CategoryName = model.CategoryName });
        }

        return ApiResult<SendCategoriesDto>.Failure(new List<string>
            { $"حدث خطاء لم نتمكن من إضافة الصنف: {model.CategoryName}" });
    }

    public async Task<ApiResult<string>> EditCategory(int id, string newName)
    {
        var result = await context.Categories.FindAsync(id);
        if (result == null)
        {
            return ApiResult<string>.Failure(new List<string>() { "لم نتمكن من إجاد الصنف المطلوب" });
        }

        if (context.Categories.Any(x => x.CategoryName == newName))
            return ApiResult<string>.Failure(new List<string>() { "هذا الصنف موجود بالفعل" });

        result.CategoryName = newName;
        await context.SaveChangesAsync();

        return ApiResult<string>.Success($"تم التعديل إلى {newName}");
    }

    public async Task<ApiResult<string>> DeleteCategory(int id)
    {
        var result = await context.Categories.FindAsync(id);
        if (result == null)
        {
            return ApiResult<string>.Failure(new List<string>() { "لم نتمكن من إجاد الصنف المطلوب" });
        }
        context.Categories.Remove(result);
        await context.SaveChangesAsync();

        return ApiResult<string>.Success("");

    }
}