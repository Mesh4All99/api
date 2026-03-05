using Application_Layer.MappingProfile;
using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class PlaceService : IPlaceService
{
    private readonly ApplicationDbContext _dbContext;

    public PlaceService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    // بحث عن محل
    public async Task<ApiResult<List<MainPage>>> SearchPlaces(string searchQuery)
    {
        var query = await _dbContext.PlaceDetails
            .Where(x => x.Place!.State == PlaceStatus.Active)
            .Where(x => x.PlaceName.ToLower().Trim().Contains(searchQuery.ToLower().Trim()))
            .Select(x => new MainPage
            {
                Id = x.Place!.PlaceId,
                Name = x.PlaceName,
                Address = x.Address,
                TotalReviews = x.Place.Rates.Count,
                AverageRating =
                    x.Place.Rates.Any() ? x.Place.Rates.Average(r => r.RateValue).ToString("F1") : "0.0",
                CategoryName = x.SubCategory.Category.CategoryName,
                ImageUrl = x.Images!.FirstOrDefault()!.ImageUrl,
            })
            .AsNoTracking()
            .AsSplitQuery()
            .ToListAsync();
        return ApiResult<List<MainPage>>.Success(query);
    }

    public async Task<ApiResult<List<MainPage>>> RecommendedPlacesAsync(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        int minReviews = 5;
        double defaultRating = 3.0;

        var mainQuery = _dbContext.Places
            .AsNoTracking()
            .Where(p => p.State == PlaceStatus.Active);

        if (!string.IsNullOrEmpty(categoryName))
        {
            mainQuery = mainQuery.Where(p => p.PlaceDetails!.SubCategory.Category.CategoryName.ToLower().Trim() == categoryName.ToLower().Trim());
        }

        var secondQuery = mainQuery.Select(p => new
        {
            p.PlaceId,
            p.PlaceDetails!.PlaceName,
            p.PlaceDetails.SubCategory.Category.CategoryName,
            p.PlaceDetails.Address,
            ImageUrl = p.PlaceDetails.Images!.Select(x => x.ImageUrl).FirstOrDefault(),
            RatingCount = p.Rates.Count,
            AverageRating = p.Rates.Any() ? p.Rates.Average(r => r.RateValue) : 0,
            p.CreatedAt
        }).Select(x => new
        {
            x.PlaceId,x.PlaceName, x.ImageUrl, x.CategoryName, x.Address, x.CreatedAt, x.AverageRating, x.RatingCount,
            Score = (x.AverageRating * x.RatingCount + defaultRating * minReviews)
                    / (x.RatingCount + minReviews)
        }).OrderByDescending(x=>x.Score);

        var final = await secondQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new MainPage
            {
                Id = x.PlaceId,
                Name = x.PlaceName,
                CategoryName = x.CategoryName,
                Address = x.Address,
                ImageUrl = x.ImageUrl,
                AverageRating = x.AverageRating.ToString("F1"),
                TotalReviews = x.RatingCount,
            }).ToListAsync();
        return ApiResult<List<MainPage>>.Success(final);
    }

    // الأعلى تقيماً
    public async Task<ApiResult<List<MainPage>>> HighestRatingPlacesAsync(string? categoryName, int pageNumber = 1, int pageSize = 10)
    {
        var mainQuery = _dbContext.Places
            .AsNoTracking()
            .Where(p => p.State == PlaceStatus.Active);

        if (!string.IsNullOrEmpty(categoryName))
        {
            mainQuery = mainQuery.Where(p => p.PlaceDetails!.SubCategory.Category.CategoryName.ToLower().Trim() == categoryName.ToLower().Trim());
        }

        var secondQuery = mainQuery.Select(p => new
        {
            p.PlaceId,
            p.PlaceDetails!.PlaceName,
            p.PlaceDetails.SubCategory.Category.CategoryName,
            p.PlaceDetails.Address,
            ImageUrl = p.PlaceDetails.Images!.Select(x => x.ImageUrl).FirstOrDefault(),
            RatingCount = p.Rates.Count,
            AverageRating = p.Rates.Any() ? p.Rates.Average(r => r.RateValue) : 0,
            p.CreatedAt
        });
        return ApiResult<List<MainPage>>.Success(await secondQuery
            .OrderByDescending(x=>x.AverageRating)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new MainPage
            {
                Id = x.PlaceId,
                Name = x.PlaceName,
                CategoryName = x.CategoryName,
                Address = x.Address,
                ImageUrl = x.ImageUrl,
                AverageRating = x.AverageRating.ToString("F1"),
                TotalReviews = x.RatingCount,
            }).ToListAsync());
    }

    // المحلات الاجدد
    public async Task<ApiResult<List<MainPage>>> NewestPlacesAsync(string? categoryName,int pageNumber, int pageSize)
    {
        var mainQuery = _dbContext.Places
            .AsNoTracking()
            .Where(p => p.State == PlaceStatus.Active);

        if (!string.IsNullOrEmpty(categoryName))
        {
            mainQuery = mainQuery.Where(p => p.PlaceDetails!.SubCategory.Category.CategoryName.ToLower().Trim() == categoryName.ToLower().Trim());
        }

        var secondQuery = mainQuery.Select(p => new
        {
            p.PlaceId,
            p.PlaceDetails!.PlaceName,
            p.PlaceDetails.SubCategory.Category.CategoryName,
            p.PlaceDetails.Address,
            ImageUrl = p.PlaceDetails.Images!.Select(x => x.ImageUrl).FirstOrDefault(),
            RatingCount = p.Rates.Count,
            AverageRating = p.Rates.Any() ? p.Rates.Average(r => r.RateValue) : 0,
            p.CreatedAt
        });
        return ApiResult<List<MainPage>>.Success(await secondQuery
            .OrderByDescending(x=>x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new MainPage
            {
                Id = x.PlaceId,
                Name = x.PlaceName,
                CategoryName = x.CategoryName,
                Address = x.Address,
                ImageUrl = x.ImageUrl,
                AverageRating = x.AverageRating.ToString("F1"),
                TotalReviews = x.RatingCount,
            }).ToListAsync());
    }
    // الحصول على محلات فئة معينة بالإضافة إلى القدرة على فلترة المحلات عن طريق الفئات الخاصة + فلاتر عامة.
    public async Task<ApiResult<List<CategoryPageDTO>>> GetCategoryPlaces(CategoriesPageRequest model)
    {
        var mainRequest = _dbContext.PlaceDetails
            .Where(x => x.Place!.State == PlaceStatus.Active)
            .Select(n => new
            {
                Id = n.Place!.PlaceId,
                Name = n.PlaceName,
                n.Address,
                n.Place.CreatedAt,
                AverageRating = n.Place.Rates.Average(r => r.RateValue),
                TotalReviews = n.Place.Rates.Count,
                ImageUrl = n.Images!.Any() ? n.Images!.Select(x => x.ImageUrl).ToList() : new List<string>(),
                n.SubCategory,
                n.SubCategory.Category,
            }).AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(model.CategoryName))
        {
            mainRequest = mainRequest.Where(x => x.Category.CategoryName.ToLower().Trim() == model.CategoryName.ToLower().Trim());
        }

        if (!string.IsNullOrWhiteSpace(model.SubCategoryName))
        {
            mainRequest = mainRequest
                .Where(x => x.SubCategory.Name.ToLower().Trim() == model.SubCategoryName!.ToLower().Trim());
        }
        
        var filterPlaces =  model.SortingOptions switch
        {
            SortingOptions.LowestRating => mainRequest.OrderBy(x => x.AverageRating),
            SortingOptions.MostReviewed => mainRequest.OrderByDescending(x => x.TotalReviews),
            SortingOptions.LeastReviewed => mainRequest.OrderBy(x => x.TotalReviews),
            SortingOptions.Newest => mainRequest.OrderByDescending(x => x.CreatedAt),
            SortingOptions.Earliest => mainRequest.OrderBy(x => x.CreatedAt),
            _ => mainRequest.OrderByDescending(x => x.AverageRating)
        };

        var getPlaces = await filterPlaces
            .Select(o => new CategoryPageDTO
            {
                Id = o.Id,
                Name = o.Name,
                Address = o.Address,
                AverageRating = o.AverageRating,
                TotalReviews = o.TotalReviews,
                ImageUrl = o.ImageUrl
            }).AsNoTracking().AsSplitQuery().ToListAsync();
        getPlaces = getPlaces.Skip((model.PageNumber -1) * model.PageNumber).Take(model.PageSize).ToList();
        
        return  ApiResult<List<CategoryPageDTO>>.Success(getPlaces);
    }
    
    public async Task<ApiResult<DetailsOfPlaceSectionDto>> GetPlaceBasicInfo(int placeId)
    {
        var data = await _dbContext.Places
            .AsNoTracking()
            .Where(x => x.PlaceId == placeId)
            .Select(x => new DetailsOfPlaceSectionDto()
            {
                Id = x.PlaceId,
                Name = x.PlaceDetails!.PlaceName,
                TotalReviews = x.Rates.Count,
                AvgRating = x.Rates.Any() ? x.Rates.Average(avg => avg.RateValue) : 0,
                WorkingDays = x.PlaceDetails.WorkingHours,
                Description = x.PlaceDetails.Description,
                Address = x.PlaceDetails.Address,
                Contacts = x.PlaceDetails.Phones.Select(p => p.Number).ToList()!,
                ImgUrls = x.PlaceDetails.Images!.Select(i => i.ImageUrl).ToList()!,
            })
            .AsSplitQuery()
            .FirstOrDefaultAsync();
        if (data == null)
        {
            return ApiResult<DetailsOfPlaceSectionDto>.Failure(new List<string>(){"لم يتم إجاد المحل المطلوب"});   
        }
        return ApiResult<DetailsOfPlaceSectionDto>.Success(data);
    }

    public async Task<ApiResult<RatesDto>> RatesAndCountTab(int placeId, CommentFilter? filter, int page = 1, int pageSize = 10)
    {
        // حساب عدد كل نجمة
        var placeData = await _dbContext.Places
            .Where(r => r.PlaceId == placeId)
            .Select(x => new
            {
                FiveStar = x.Rates.Count(r => r.RateValue == 5),
                FourStar = x.Rates.Count(r => r.RateValue == 4),
                ThreeStar = x.Rates.Count(r => r.RateValue == 3),
                TwoStar = x.Rates.Count(r => r.RateValue == 2),
                OneStar = x.Rates.Count(r => r.RateValue == 1),
                TotalNotes = x.Rates.Count(r => !string.IsNullOrWhiteSpace(r.Note)),
                AverageRating = x.Rates.Any() ? x.Rates.Average(r => r.RateValue) : 0
            }).FirstOrDefaultAsync();

        if (placeData == null) return ApiResult<RatesDto>.Failure(new List<string>(){"لم يتم إجاد التقيم المطلوب"});

        // الحصول على الملاحظات + معلومات كل مستخدم
        var notesQuery = _dbContext.Rates
            .Include(x => x.User)
            .Where(r => r.PlaceId == placeId && !string.IsNullOrWhiteSpace(r.Note));
        
        notesQuery = filter switch
        {
            CommentFilter.HighestRating => notesQuery.OrderByDescending(r => r.RateValue),
            CommentFilter.LowestRating => notesQuery.OrderBy(r => r.RateValue),
            CommentFilter.Earliest => notesQuery.OrderBy(r => r.CreatedAt),
            CommentFilter.Latest => notesQuery.OrderByDescending(r => r.CreatedAt),
            _ => notesQuery.OrderByDescending(r => r.CreatedAt)
        };

        var notesList = await notesQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        return ApiResult<RatesDto>.Success(new RatesDto
        {
            AverageRating = placeData.AverageRating,
            NotesCount = placeData.TotalNotes,
            OneToFiveRating = new OneToFiveRating
            {
                FiveStar = placeData.FiveStar,
                FourStar = placeData.FourStar,
                ThreeStar = placeData.ThreeStar,
                TwoStar = placeData.TwoStar,
                OneStar = placeData.OneStar
            },
            Rates = notesList.Select(r => new UserRate()
            {
                UserName = r.User.UserName!,
                Rate = r.RateValue,
                Note =  r.Note,
                CreatedAt =  r.CreatedAt,
                UserImage = r.User.Avatar!
            }).ToList(),
        });
    }
}