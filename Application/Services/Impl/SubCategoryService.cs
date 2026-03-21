using Application_Layer.Models.ReciveDTOs.SubcategoryController;
using Application_Layer.Models.SendDTO.subcategory;
using Ardalis.Result;
using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class SubCategoryService(ApplicationDbContext context) : ISubCategoryService
{
    public async Task<Result<List<CategorySubCategoryResponse>>> GetAllCategoriesWithSubCategories(int pageNumber, int pageSize)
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
        return Result<List<CategorySubCategoryResponse>>.Success(result);
    }

    public async Task<Result<List<SubCategoryResponse>>> GetSubCategories(int categoryId, int pageNumber, int pageSize)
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
        return  Result<List<SubCategoryResponse>>.Success(subCategories);
    }

    public async Task<Result<AddSubCategoryRequest>> AddSubCategory(AddSubCategoryRequest request)
    {
        var category = await context.Categories.FindAsync(request.CategoryId);
        if (category == null)
            Result<AddSubCategoryRequest>.NotFound($"Category with ID {request.CategoryId} not found.");
        
        var subCategoryExists = await context.SubCategories
            .AnyAsync(x => x.Name.Trim().ToLower() == request.SubCategoryName.Trim().ToLower());

        if (subCategoryExists) 
        {
            return Result.Conflict("This sub-category name already exists.");
        }

        var newSubCategory = new SubCategory
        {
            CategoryId = request.CategoryId,
            Name = request.SubCategoryName,
        };

        context.SubCategories.Add(newSubCategory);

        var saveResult = await context.SaveChangesAsync() > 0;
        if (!saveResult)
        {
            return Result.Error("An error occurred while saving the sub-category.");
        }

        return Result.Success(request);
    }

    public async Task<Result<UpdateSubCategoryRequest>> UpdateSubCategory(int subCategoryId, int categoryId,
        string? newName)
    {
        var subcategory = await context.SubCategories.FindAsync(subCategoryId);
        if (subcategory == null)
        {
            return Result.NotFound("The requested sub-category was not found.");
        }

        var categoryExists = await context.Categories.AnyAsync(i => i.CategoryId == categoryId);
        if (!categoryExists)
        {
            return Result.Invalid(new ValidationError("The provided Category ID does not exist."));
        }
        
        if (!string.IsNullOrWhiteSpace(newName))
        {
            subcategory.Name = newName;
        }
        subcategory.CategoryId = categoryId;

        await context.SaveChangesAsync();

        return Result.Success(new UpdateSubCategoryRequest
        {
            CategoryId = categoryId,
            SubCategoryName = subcategory.Name 
        });
    }

    public async Task<Result> DeleteSubCategory(int subCategoryId)
    {
        var subcategory = await context.SubCategories.FindAsync(subCategoryId);
        if (subcategory == null)
            return Result.NotFound("The requested sub-category was not found.");
        context.SubCategories.Remove(subcategory);
        if (await context.SaveChangesAsync() <= 0)
            return Result.Error("Could not save to database.");
        await context.SaveChangesAsync();
        return Result.Success();
    }
}