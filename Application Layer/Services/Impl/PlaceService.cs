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
    public async Task<ApiResult<List<MainPagePlacesDto>>> SearchPlaces(string placeName)
    {
        if (string.IsNullOrEmpty(placeName))
        {
            return ApiResult<List<MainPagePlacesDto>>.Failure(
                new List<string>() { "الرجاء إدخال اسم صحيح ليس فارغاً." });
        }

        return ApiResult<List<MainPagePlacesDto>>.Success(await _dbContext.PlaceDetails
            .AsNoTracking()
            .Include(x => x.Place)
            .AsSplitQuery()
            .Where(x => x.Place!.State == PlaceStatus.Active)
            .Where(x => x.PlaceName.Contains(placeName))
            .Select(x => x.MapToPlaceDto())
            .ToListAsync());
    }

    // مقترحات المحلات
    public async Task<ApiResult<List<MainPagePlacesDto>>> RecommendedPlacesAsync(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        int minReviews = 5;
        double defaultRating = 3.0;

        var mainQuery = _dbContext.Places
            .AsNoTracking()
            .Where(p => p.State == PlaceStatus.Active);

        if (!string.IsNullOrEmpty(categoryName))
        {
            mainQuery = mainQuery.Where(p => p.PlaceDetails!.Type.ToLower().Contains(categoryName.ToLower()));
        }

        var secondQuery = mainQuery.Select(p => new
        {
            p.PlaceDetailsId,
            p.PlaceDetails!.PlaceName,
            p.PlaceDetails.Type,
            p.PlaceDetails.Address,
            ImageUrl = p.PlaceDetails.Images!.Select(x => x.ImageUrl).FirstOrDefault(),
            RatingCount = p.Rates.Count,
            AverageRating = p.Rates.Any() ? p.Rates.Average(r => r.RateValue) : defaultRating,
            p.CreatedAt
        }).Select(x => new
        {
            x.PlaceDetailsId,x.PlaceName, x.ImageUrl, x.Type, x.Address, x.CreatedAt, x.AverageRating, x.RatingCount,
            Score = (x.AverageRating * x.RatingCount + defaultRating * minReviews)
                    / (x.RatingCount + minReviews)
        });
        return ApiResult<List<MainPagePlacesDto>>.Success(await secondQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new MainPagePlacesDto
            {
                Id = x.PlaceDetailsId,
                Name = x.PlaceName,
                Type = x.Type,
                Address = x.Address,
                ImageUrl = x.ImageUrl,
                AverageRating = x.AverageRating,
                Score = x.Score,
                TotalReviews = x.RatingCount,
            }).ToListAsync());
    }

    // الأعلى تقيماً
    public async Task<ApiResult<List<MainPagePlacesDto>>> HighestRatingPlacesAsync(string? categoryName, int pageNumber = 1, int pageSize = 10)
    {
        var data = _dbContext.PlaceDetails
            .Include(x => x.Place)
            .Where(x => x.Place!.State == PlaceStatus.Active);
        if (!string.IsNullOrWhiteSpace(categoryName))
        {
            data = data.Where(p => p.Type.ToLower().Contains(categoryName.ToLower()));
        }
        var finalData = await data.OrderByDescending(x => x.Place!.Rates.Average(r => r.RateValue))
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => x.MapToPlaceDto())
            .ToListAsync();
        return ApiResult<List<MainPagePlacesDto>>.Success(finalData);
    }

    // المحلات الاجدد
    public async Task<ApiResult<List<MainPagePlacesDto>>> NewestPlacesAsync(string? categoryName,int pageNumber, int pageSize)
    {
        var data =_dbContext.PlaceDetails
            .Include(x => x.Place)
            .Where(x => x.Place!.State == PlaceStatus.Active);
        if (!string.IsNullOrWhiteSpace(categoryName))
        {
            data = data.Where(p => p.Type.ToLower().Contains(categoryName.ToLower()));
        }

        var finalData= await data.OrderByDescending(x => x.Place!.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => x.MapToPlaceDto())
            .ToListAsync();
        return ApiResult<List<MainPagePlacesDto>>.Success(finalData);
    }

    // الحصول على محلات فئة معينة بالإضافة إلى القدرة على فلترة المحلات عن طريق الفئات الخاصة + فلاتر عامة.
    public async Task<ApiResult<List<CategoriesPageDto>>> GetCategoryPlacesWithFilter(CategoriesPageRequest model)
    {
        var query = _dbContext.PlaceDetails.Include(x => x.Place)
            .AsNoTracking()
            .AsSplitQuery()
            .Where(x => x.CategoryId == model.CategoryId && x.Place!.State == PlaceStatus.Active)
            .AsQueryable();
        if (model.SubCategoryId.HasValue)
        {
            query = query.Where(x => x.SubCategoryId == model.SubCategoryId);
        }

        if (model.SortingOptions.HasValue)
        {
            var result = model.SortingOptions switch
            {
                SortingOptions.HighestRating => query.OrderByDescending(x => x.Place!.Rates.Average(r => r.RateValue)),
                SortingOptions.MostReviewed => query.OrderByDescending(x => x.Place!.Rates.Count),
                SortingOptions.Newest => query.OrderByDescending(x => x.Place!.CreatedAt)
            };
            return ApiResult<List<CategoriesPageDto>>.Success(await result.Select(x => x.MapToCategoriesPageRequest()).ToListAsync());
        }

        return ApiResult<List<CategoriesPageDto>>.Success(await query.Select(x => x.MapToCategoriesPageRequest()).ToListAsync());
    }

    public async Task<ApiResult<PlaceDetailedDto>> GetPlaceBasicInfo(int placeId)
    {
        var data = await _dbContext.Places
            .AsNoTracking()
            .Where(x => x.PlaceId == placeId)
            .Select(x => new PlaceDetailedDto()
            {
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
            return ApiResult<PlaceDetailedDto>.Failure(new List<string>(){"لم يتم إجاد المحل المطلوب"});   
        }
        return ApiResult<PlaceDetailedDto>.Success(data);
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

        if (placeData == null) return ApiResult<RatesDto>.Failure(new List<string>(){"لم يتم إجاد المحل المطلوب"});

        // الكويري الحقيقي يبدا من هنا.
        var ratesQuery = _dbContext.Rates
            .Where(r => r.PlaceId == placeId && !string.IsNullOrWhiteSpace(r.Note));
        
        ratesQuery = filter switch
        {
            CommentFilter.HighestRating => ratesQuery.OrderByDescending(r => r.RateValue),
            CommentFilter.LowestRating => ratesQuery.OrderBy(r => r.RateValue),
            CommentFilter.Earliest => ratesQuery.OrderBy(r => r.CreatedAt),
            _ => ratesQuery.OrderByDescending(r => r.CreatedAt)
        };

        var ratesList = await ratesQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        return ApiResult<RatesDto>.Success(new RatesDto
        {
            OneToFiveRating = new OneToFiveRating
            {
                FiveStar = placeData.FiveStar,
                FourStar = placeData.FourStar,
                ThreeStar = placeData.ThreeStar,
                TwoStar = placeData.TwoStar,
                OneStar = placeData.OneStar
            },
            NotesCount = placeData.TotalNotes,
            Rates = ratesList.Select(r => r.MapToUserRate()).ToList(),
            AverageRating = placeData.AverageRating,
        });
    }
}