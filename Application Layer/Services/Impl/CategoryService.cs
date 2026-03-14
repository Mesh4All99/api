using Application_Layer.MappingProfile;
using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.SendDTO.CategoryController;
using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class CategoryService(ApplicationDbContext context) : ICategoryService
{
    public async Task<Result<List<SendCategoriesDto>>> GetCategories()
    {
        var result = await context.Categories.AsNoTracking().Select(x => x.MapToSendAllCategoriesDto()).ToListAsync();
        return Result<List<SendCategoriesDto>>.Success(result);
    }

    public async Task<Result<SendCategoriesDto>> GetCategory(int id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category == null)
        {
            return Result<SendCategoriesDto>.NotFound();
        }
        return Result<SendCategoriesDto>.Success(category.MapToSendAllCategoriesDto());
    }

    public async Task<Result<AddCategoryRequest>> AddCategory(AddCategoryRequest model)
    {
        if (context.Categories.Any(x => x.CategoryName == model.CategoryName))
            return Result<AddCategoryRequest>.Conflict("This category is already added.");
        context.Categories.Add(model.MapCategoryDtoToCategory());
        
        if (await context.SaveChangesAsync() <= 0)
            return Result<AddCategoryRequest>.Error("Could not save to database.");
        
        await context.SaveChangesAsync();
        return Result<AddCategoryRequest>.Success(new AddCategoryRequest { CategoryName = model.CategoryName });
    }

    public async Task<Result<string>> EditCategory(int id, string newName)
    {
        var result = await context.Categories.FindAsync(id);
        if (result == null)
        {
            return Result<string>.NotFound();
        }

        if (context.Categories.Any(x => x.CategoryName == newName))
            return Result<string>.Conflict("This category is already exists.");

        result.CategoryName = newName;
        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<string>> DeleteCategory(int id)
    {
        var result = await context.Categories.FindAsync(id);
        if (result == null)
        {
            return Result<string>.NotFound();
        }
        context.Categories.Remove(result);
        await context.SaveChangesAsync();

        return Result.Success();
    }
}