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

    public async Task<CategoryResult> GetCategory(int id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category == null)
        {
            return new CategoryResult()
            {
                IsSuccess = false,
                Message = "لم نستطع إجاد الصنف",
            };
        }

        return new CategoryResult()
        {
            IsSuccess = true,
            Message = "تم إجاد الصنف المطلوب",
            Category = category.MapToSendAllCategoriesDto()
        };
    }

    public async Task<CategoryResult> AddCategory(AddCategoryModelDto model)
    {
        if (context.Categories.Any(x => x.CategoryName == model.CategoryName))
            return new CategoryResult() { IsSuccess = false, Message = "الصنف موجود بالفعل" };
        context.Categories.Add(model.MapCategoryDtoToCategory());
        if (await context.SaveChangesAsync() > 0)
        {
            await context.SaveChangesAsync();
            return new CategoryResult()
            {
                IsSuccess = true,
                Message = "تمت إضافة الصنف بنجاح"
            };
        }
        return new CategoryResult()
        {
            IsSuccess = false,
            Message = $"حدث خطاء لم نتمكن من إضافة الصنف: {model.CategoryName}"
        };
    }

    public async Task<CategoryResult> EditCategory(int id, string newName)
    {
        var result = await context.Categories.FindAsync(id);
        if (result == null)
        {
            return new CategoryResult()
            {
                IsSuccess = false,
                Message = "لم نتمكن من إجاد الصنف المطلوب"
            };
        }

        if (context.Categories.Any(x => x.CategoryName == newName))
            return new CategoryResult { IsSuccess = false, Message = "هذا الصنف موجود بالفعل" };
        
        result.CategoryName = newName;
        await context.SaveChangesAsync();
        
        return new CategoryResult()
        {
            IsSuccess = true,
            Message = $"تم التعديل إلى {newName}"
        };
    }

    public async Task<CategoryResult> DeleteCategory(int id)
    {
        var result = await context.Categories.FindAsync(id);
        if (result == null)
        {
            return new CategoryResult()
            {
                IsSuccess = false,
                Message = "لم نتمكن من إجاد الصنف المطلوب"
            };
        }
        context.Categories.Remove(result);
        await context.SaveChangesAsync();

        return new CategoryResult()
        {
            IsSuccess = true,
            Message = "تم الحذف",
            Category = result.MapToSendAllCategoriesDto()
        };

    }
}