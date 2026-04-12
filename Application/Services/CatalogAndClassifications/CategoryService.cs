using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.ReciveDTOs.CategoryDTOs;
using Application_Layer.Models.ReciveDTOs.StoreDTOs;
using Ardalis.Result;
using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;
using System.Net;

namespace Application_Layer.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }
        public IQueryable<Category> CategoryFilter(IQueryable<Category> query, string search)
        {

            if (string.IsNullOrWhiteSpace(search))
                return query;

            return query.Where(x => EF.Functions.Like(x.CategoryName, $"%{search}%"));

        }



        //public async Task<Result<CategoryListResponse>> GetCategoryAllAsync(string? search)
        //{


        //    var query = _context.Categories.Include(x=>x.SubCategories).AsNoTracking();
        //    if (!string.IsNullOrEmpty(search))
        //    {
        //        query = CategoryFilter(query, search);
        //    }

        //    var totalCount = await query.CountAsync();

        //    if (totalCount == 0)
        //    {
        //        return Result<CategoryListResponse>.NotFound(

        //            "·„ Ì „ «·⁄ÀÊ— ⁄·Ï »Ì«‰« ");
        //    }

        //    var categories = await query.Select(x => new CategoryResponse
        //    {
        //        CategoryIcon = x.CategoryIcon,
        //        CategoryName = x.CategoryName,
        //        SubCategory = x.SubCategories.Select(x => new SupCategoryResponseDto
        //        {
        //            SupCategoryName = x.Name,
        //            SupCategoryID = x.SubCategoryId,


        //        }).ToList()
        //    }).ToListAsync();

        //    if (categories != null)
        //    {
        //        return Result<CategoryListResponse>.Success(new CategoryListResponse
        //        {
        //            categories = categories,
        //            totalCount = categories.Count()
        //        }, " „ Ã·» »Ì«‰« ");
        //    }
        //    return Result<CategoryListResponse>.Error( "›‘· «·⁄„·Ì… ");



        //}


        public async Task<Result<CategoryListResponse>> GetCategoryAllAsync(string? search)
        {
            IQueryable<Category> query = _context.Categories
                .AsNoTracking();

            if (!string.IsNullOrEmpty(search))
            {
                query = CategoryFilter(query, search);
            }

            var categories = await query
                .Select(x => new CategoryResponse
                {
                    CategoryIcon = x.CategoryIcon,
                    CategoryName = x.CategoryName,
                    SubCategory = x.SubCategories.Select(s => new SupCategoryResponseDto
                    {
                        SupCategoryName = s.Name,
                        SupCategoryID = s.SubCategoryId
                    }).ToList()
                })
                .ToListAsync();

            if (!categories.Any())
            {
                return Result<CategoryListResponse>.NotFound("·„ Ì „ «·⁄ÀÊ— ⁄·Ï »Ì«‰« ");
            }

            return Result<CategoryListResponse>.Success(
                new CategoryListResponse
                {
                    categories = categories,
                    totalCount = categories.Count
                },
                " „ Ã·» «·»Ì«‰« "
            );
        }





        public async Task<Result<CreateCategoryDto>> CreateCategory(CreateCategoryDto dto)
        {
            if (dto == null)
                return Result<CreateCategoryDto>.Error( "›‘· «·⁄„·Ì…");

            var entity = CreateCategoryDto.ToEntity(dto);

            if (_context.Categories.Any(x=>x.CategoryName==dto.CategoryName))
            {
                return Result<CreateCategoryDto>.Error( " „ÊÃÊœ «·›∆… »«·›⁄·");

            }

            if (dto.CategoryIcon != null)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Categoryimg");

                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + dto.CategoryIcon.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.CategoryIcon.CopyToAsync(fileStream);
                }

                entity.CategoryIcon = "/Categoryimg/" + uniqueFileName;
            }

            await _context.Categories.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Result<CreateCategoryDto>.Success(dto, " „  «·≈÷«›… »‰Ã«Õ");
        }


        public async Task<Result<UpdateCategoryDto>> UpdateCategory(int id, UpdateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                UpdateCategoryDto.UpdateEntity(category, dto);
                await _context.SaveChangesAsync();
                return Ardalis.Result.Result<UpdateCategoryDto>.Success(dto, " „ «· ⁄œÌ· »‰Ã«Õ");
            }
            else
            {
                return Ardalis.Result.Result<UpdateCategoryDto>.NotFound( "·„ Ì „ «·⁄ÀÊ— ⁄·Ï »Ì«‰« ");
            }
        }


        public async Task<Result<string>> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                return Ardalis.Result.Result<string>.Success(" „ Õ–› »‰Ã«Õ");
            }
            else
            {
                return Result<string>.NotFound( "·„ Ì „ ⁄ÀÊ— ⁄·ÌÂ ·Ì Õ–›Â");
            }

        }

        public async Task<Result<CategoryResponse>> GetCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return Ardalis.Result.Result<CategoryResponse>
                    .NotFound( "·„ Ì „ «·⁄ÀÊ— ⁄·Ï «·›∆…");
            }

            var response = new CategoryResponse
            {
                CategoryName = category.CategoryName,
                CategoryIcon = category.CategoryIcon,
                SubCategory = category.SubCategories.Select(x=>new SupCategoryResponseDto
                {
                    SupCategoryID=x.SubCategoryId,
                    SupCategoryName=x.Name,
                    

                }).ToList()
            };

            return Ardalis.Result.Result<CategoryResponse>
                .Success(response, " „ «·⁄ÀÊ— ⁄·Ï «·›∆…");
        }
    }
}
