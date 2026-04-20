using Application_Layer.Models.SendDTO.CategoryController;

namespace Application_Layer.Services.CatalogAndClassifications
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
                    SubCategory = x.SubCategories.Select(s => new SubCategoryResponse
                    {
                        SubCategoryName = s.Name,
                        SubCategoryId = s.SubCategoryId
                    }).ToList()
                })
                .ToListAsync();

            if (!categories.Any())
            {
                return Result<CategoryListResponse>.NotFound("لم يتم العثور على الفئة");
            }

            return Result<CategoryListResponse>.Success(
                new CategoryListResponse
                {
                    categories = categories,
                    totalCount = categories.Count
                },
                "تم جلب البيانات بنجاح"
            );
        }

        public async Task<Result<CreateCategoryDto>> CreateCategory(CreateCategoryDto dto)
        {
            if (dto == null)
                return Result<CreateCategoryDto>.Error("البيانات فارغة");

            var entity = CreateCategoryDto.ToEntity(dto);

            if (_context.Categories.Any(x => x.CategoryName == dto.CategoryName))
            {
                return Result<CreateCategoryDto>.Error("الفئة موجودة مسبقاً");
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

            return Result<CreateCategoryDto>.Success(dto, "تمت الإضافة بنجاح");
        }

        public async Task<Result<UpdateCategoryDto>> UpdateCategory(int id, UpdateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                UpdateCategoryDto.UpdateEntity(category, dto);
                await _context.SaveChangesAsync();
                return Result<UpdateCategoryDto>.Success(dto, "تم التعديل بنجاح");
            }
            else
            {
                return Result<UpdateCategoryDto>.NotFound("لم يتم العثور على الفئة");
            }
        }

        public async Task<Result<string>> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                return Result<string>.Success("تم الحذف بنجاح");
            }
            else
            {
                return Result<string>.NotFound("لم يتم العثور على الفئة");
            }
        }

        public async Task<Result<CategoryResponse>> GetCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return Result<CategoryResponse>.NotFound("لم يتم العثور على الفئة");
            }

            var response = new CategoryResponse
            {
                CategoryName = category.CategoryName,
                CategoryIcon = category.CategoryIcon,
                SubCategory = category.SubCategories.Select(x => new SubCategoryResponse
                {
                    SubCategoryId = x.SubCategoryId,
                    SubCategoryName = x.Name,
                }).ToList()
            };

            return Result<CategoryResponse>.Success(response, "تم العثور على الفئة");
        }
    }
}
