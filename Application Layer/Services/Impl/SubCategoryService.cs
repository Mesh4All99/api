using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.SubcategoryController;
using Application_Layer.Models.SendDTO.subcategory;
using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class SubCategoryService(ApplicationDbContext context) : ISubCategoryService
{
    public async Task<ApiResult<List<CategorySubCategoryResponse>>> GetAllCategoriesWithSubCategories(int pageNumber, int pageSize)
    {
        var result = await context.Categories.AsNoTracking()
            .Include(x => x.SubCategories)
            .Select(o => new CategorySubCategoryResponse
            {
                CategoryId = o.CategoryId,
                CategoryName = o.CategoryName,
                SubCategories = o.SubCategories.Select(x => new SubCategoryResponse
                {
                    SubCategoryId = x.SubCategoryId,
                    SubCategoryName = x.Name
                }).ToList()
            }).Skip((pageNumber - 1) * pageSize).Take(pageSize).AsSplitQuery().ToListAsync();
        return ApiResult<List<CategorySubCategoryResponse>>.Success(result);
    }

    public async Task<ApiResult<List<SubCategoryResponse>>> GetSubCategories(int categoryId, int pageNumber, int pageSize)
    {
        var subCategories = await context.SubCategories
            .Include(x => x.Category)
            .Where(x => x.CategoryId == categoryId)
            .Select(x => new SubCategoryResponse
            {
                SubCategoryId =  x.SubCategoryId,
                SubCategoryName = x.Name
            }).AsNoTracking().AsSplitQuery().Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .ToListAsync();
        return  ApiResult<List<SubCategoryResponse>>.Success(subCategories);
    }

    public async Task<ApiResult<AddSubCategoryRequest>> AddSubCategory(AddSubCategoryRequest request)
    {
        var category = await context.Categories.FindAsync(request.CategoryId);
        if (category == null)
            ApiResult<AddSubCategoryRequest>.Failure(new List<string> { "لا يوجد فئة بالاي دي المدخل" });
        
        var subcategory = context.SubCategories.Where(x => x.Name.Contains(request.SubCategoryName));
        
        if (subcategory.Any()) return ApiResult<AddSubCategoryRequest>.Failure(new List<string> {"المحل مضاف بالفعل!"});
        context.SubCategories.Add(new SubCategory
        {
            CategoryId = request.CategoryId,
            Name =  request.SubCategoryName,
        });
        if (await context.SaveChangesAsync() <= 0)
            return ApiResult<AddSubCategoryRequest>.Failure(new List<string> { "لم يتم حفظ الفئة الخصة" });
        await context.SaveChangesAsync();

        return ApiResult<AddSubCategoryRequest>.Success(request);
    }

    public async Task<ApiResult<UpdateSubCategoryRequest>> UpdateSubCategory(int subCategoryId,int categoryId,string? newName)
    {
        var subcategory = await context.SubCategories.FindAsync(subCategoryId);
        if (subcategory == null) return ApiResult<UpdateSubCategoryRequest>.Failure(new List<string> {"لم يتم إجاد الصنف الخاص المطلوب"});
        if (!string.IsNullOrWhiteSpace(newName))
        {
            subcategory.Name = newName;
        }

        var categoryIds = await context.Categories.Select(i => i.CategoryId).ToListAsync();
        if (!categoryIds.Contains(categoryId))
        {
            return ApiResult<UpdateSubCategoryRequest>.Failure(new List<string> { "الاي دي المعطى لايحمل أي فئة عامة" });
        }
        subcategory.CategoryId = categoryId;

        if (await context.SaveChangesAsync() <= 0)
            return ApiResult<UpdateSubCategoryRequest>.Failure(new List<string> { "لم يتم حفظ البيانات الجديدة" });
        await context.SaveChangesAsync();
        return ApiResult<UpdateSubCategoryRequest>.Success(new UpdateSubCategoryRequest
        {
            CategoryId = categoryId,
            SubCategoryName = newName
        });
    }

    public async Task<ApiResult<string>> DeleteSubCategory(int subCategoryId)
    {
        var subcategory = await context.SubCategories.FindAsync(subCategoryId);
        if (subcategory == null)
            return ApiResult<string>.Failure(new List<string> { "لم يتم إجاد الفئة الخاصة بذلك الاي دي " });
        context.SubCategories.Remove(subcategory);
        if (await context.SaveChangesAsync() <= 0)
            return ApiResult<string>.Failure(new List<string> { "لم ينجح الحذف" });
        await context.SaveChangesAsync();
        return ApiResult<string>.Success("");
    }
}