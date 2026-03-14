using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.ReciveDTOs.CategoryDTOs;
using Application_Layer.Models.ReciveDTOs.StoreDTOs;
using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;
using System.Net;

namespace Application_Layer.Services.Impl
{
    public class CategoryService : ICategoryService
    {

        public readonly ApplicationDbContext _context;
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

        if (context.Categories.Any(x => x.CategoryName == newName))
            return Result<string>.Conflict("This category is already exists.");



        public async Task<ApiResponse<CategoryListResponse>> GetCategoryAllAsync(string? search)
        {


            var query = _context.Categories.Include(x=>x.SubCategories).AsNoTracking();
            if (!string.IsNullOrEmpty(search))
            {
                query = CategoryFilter(query, search);
            }

            var TotalCount = await query.CountAsync();

            if (TotalCount == 0)
            {
                return ApiResponse<CategoryListResponse>.Error(
                    System.Net.HttpStatusCode.NotFound,
                    "لم يتم العثور على بيانات");
            }

            var categories = await query.Select(x => new CategoryResponse
            {
                CategoryIcon = x.CategoryIcon,
                CategoryName = x.CategoryName,
                SubCategory = x.SubCategories.Select(x => new SupCategoryResponseDto
                {
                    SupCategoryName = x.Name,
                    SupCategoryID = x.SubCategoryId,
                   

                }).ToList()
            }).ToListAsync();

            if (categories != null)
            {
                return ApiResponse<CategoryListResponse>.Success(new CategoryListResponse
                {
                    categories = categories,
                    totalCount = categories.Count()
                }, "تم جلب بيانات");
            }
            return ApiResponse<CategoryListResponse>.Error(System.Net.HttpStatusCode.BadRequest, "فشل العملية ");



        }








        public async Task<ApiResponse<CreateCategoryDto>> CreateCategory(CreateCategoryDto dto)
        {
            if (dto == null)
                return ApiResponse<CreateCategoryDto>.Error(System.Net.HttpStatusCode.BadRequest, "فشل العملية");

            var entity = CreateCategoryDto.ToEntity(dto);

            if (_context.Categories.Any(x=>x.CategoryName==dto.CategoryName))
            {
                return ApiResponse<CreateCategoryDto>.Error(System.Net.HttpStatusCode.BadRequest, " موجود الفئة بالفعل");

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

            return ApiResponse<CreateCategoryDto>.Success(dto, "تمت الإضافة بنجاح");
        }


        public async Task<ApiResponse<UpdateCategoryDto>> UpdateCategory(int id, UpdateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                UpdateCategoryDto.UpdateEntity(category, dto);
                await _context.SaveChangesAsync();
                return ApiResponse<UpdateCategoryDto>.Success(dto, "تم التعديل بنجاح");
            }
            else
            {
                return ApiResponse<UpdateCategoryDto>.Error(System.Net.HttpStatusCode.NotFound, "لم يتم العثور على بيانات");
            }
        }


        public async Task<ApiResponse<string>> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                return ApiResponse<string>.Success("�� ����� �����", "�� ����� �����");
            }
            else
            {
                return ApiResponse<string>.Error(System.Net.HttpStatusCode.NotFound, "�� ��� ������ ��� ������");
            }

        }

        public async Task<ApiResponse<CategoryResponse>> GetCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return ApiResponse<CategoryResponse>
                    .Error(HttpStatusCode.NotFound, "لم يتم العثور على الفئة");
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

            return ApiResponse<CategoryResponse>
                .Success(response, "تم العثور على الفئة");
        }
    }
}
