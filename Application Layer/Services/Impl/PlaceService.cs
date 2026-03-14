using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Ardalis.Result;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class PlaceService(ApplicationDbContext dbContext) : IPlaceService
{
    // بحث عن محل
    public async Task<Result<List<MainPage>>> SearchPlaces(string searchQuery)
    {
        var query = await dbContext.Places
            .Where(x => x.State == PlaceStatus.Active)
            .Where(x => x.PlaceName.ToLower().Trim().Contains(searchQuery.ToLower().Trim()))
            .Select(x => new MainPage
            {
                Id = x.PlaceId,
                Name = x.PlaceName,
                Address = x.Address,
                TotalReviews = x.Rates.Count,
                AverageRating =
                    x.Rates.Any() ? x.Rates.Average(r => r.RateValue).ToString("F1") : "0.0",
                CategoryName = x.SubCategory.Category.CategoryName,
                ImageUrl = x.Images!.FirstOrDefault()!.ImageUrl,
            })
            .AsNoTracking()
            .AsSplitQuery()
            .ToListAsync();
        return Result<List<MainPage>>.Success(query);
    }

    public async Task<Result<List<MainPage>>> RecommendedPlacesAsync(string? categoryName, int pageNumber, int pageSize)
    {
        int minReviews = 5;
        double defaultRating = 3.0;

        var mainQuery = dbContext.Places
            .AsNoTracking()
            .Where(p => p.State == PlaceStatus.Active);

        if (!string.IsNullOrEmpty(categoryName))
        {
            mainQuery = mainQuery.Where(p => p.SubCategory.Category.CategoryName.ToLower().Trim() == categoryName.ToLower().Trim());
        }

        var secondQuery = mainQuery.Select(p => new
        {
            p.PlaceId,
            p!.PlaceName,
            p.SubCategory.Category.CategoryName,
            p.Address,
            ImageUrl = p.Images!.Select(x => x.ImageUrl).FirstOrDefault(),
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
        return Result<List<MainPage>>.Success(final);
    }

    // الأعلى تقيماً
    public async Task<Result<List<MainPage>>> HighestRatingPlacesAsync(string? categoryName, int pageNumber = 1, int pageSize = 10)
    {
        var mainQuery = dbContext.Places
            .AsNoTracking()
            .Where(p => p.State == PlaceStatus.Active);

        if (!string.IsNullOrEmpty(categoryName))
        {
            mainQuery = mainQuery.Where(p => p.SubCategory.Category.CategoryName.ToLower().Trim() == categoryName.ToLower().Trim());
        }

        var secondQuery = mainQuery.Select(p => new
        {
            p.PlaceId,
            p.PlaceName,
            p.SubCategory.Category.CategoryName,
            p.Address,
            ImageUrl = p.Images!.Select(x => x.ImageUrl).FirstOrDefault(),
            RatingCount = p.Rates.Count,
            AverageRating = p.Rates.Any() ? p.Rates.Average(r => r.RateValue) : 0,
            p.CreatedAt
        });
        return Result<List<MainPage>>.Success(await secondQuery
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
    public async Task<Result<List<MainPage>>> NewestPlacesAsync(string? categoryName, int pageNumber, int pageSize)
    {
        var mainQuery = dbContext.Places
            .AsNoTracking()
            .Where(p => p.State == PlaceStatus.Active);

        if (!string.IsNullOrEmpty(categoryName))
        {
            mainQuery = mainQuery.Where(p => p!.SubCategory.Category.CategoryName.ToLower().Trim() == categoryName.ToLower().Trim());
        }

        var secondQuery = mainQuery.Select(p => new
        {
            p.PlaceId,
            p.PlaceName,
            p.SubCategory.Category.CategoryName,
            p.Address,
            ImageUrl = p.Images.Select(x => x.ImageUrl).FirstOrDefault(),
            RatingCount = p.Rates.Count,
            AverageRating = p.Rates.Any() ? p.Rates.Average(r => r.RateValue) : 0,
            p.CreatedAt
        });
        return Result<List<MainPage>>.Success(await secondQuery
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
    public async Task<Result<List<CategoryPageDto>>> GetCategoryPlaces(CategoriesPageRequest model)
    {
        var mainRequest = dbContext.Places
            .Where(x => x.State == PlaceStatus.Active)
            .Select(n => new
            {
                Id = n.PlaceId,
                Name = n.PlaceName,
                n.Address,
                n.CreatedAt,
                AverageRating = n.Rates.Average(r => r.RateValue),
                TotalReviews = n.Rates.Count,
                ImageUrl = n.Images.Any() ? n.Images!.Select(x => x.ImageUrl).ToList() : new List<string>(),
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
            .Select(o => new CategoryPageDto
            {
                Id = o.Id,
                Name = o.Name,
                Address = o.Address,
                AverageRating = o.AverageRating,
                TotalReviews = o.TotalReviews,
                ImageUrl = o.ImageUrl
            }).AsNoTracking().Skip((model.PageNumber -1) * model.PageNumber).Take(model.PageSize).ToListAsync();
        
        return  Result<List<CategoryPageDto>>.Success(getPlaces);
    }
    
    public async Task<Result<DetailsOfPlaceSectionDto>> GetPlaceBasicInfo(int placeId)
    {
        var data = await dbContext.Places
            .AsNoTracking()
            .Where(x => x.PlaceId == placeId)
            .Select(x => new DetailsOfPlaceSectionDto
            {
                Id = x.PlaceId,
                Name = x.PlaceName,
                TotalReviews = x.Rates.Count,
                AvgRating = x.Rates.Any() ? x.Rates.Average(avg => avg.RateValue) : 0,
                WorkingDays = x.WorkingHours,
                Description = x.Description,
                Address = x.Address,
                Contacts = x.Phones.Select(p => p.Number).ToList()!,
                ImgUrls = x.Images!.Select(i => i.ImageUrl).ToList()!,
            })
            .AsSplitQuery()
            .FirstOrDefaultAsync();
        if (data == null)
        {
            return Result<DetailsOfPlaceSectionDto>.NotFound();
        }
        return Result<DetailsOfPlaceSectionDto>.Success(data);
    }

    public async Task<Result<PlaceRatesDto>> RatesAndCountTab(int placeId, CommentFilter? filter, int pageNumber = 1, int pageSize = 10)
    {
        // حساب عدد كل نجمة
        var ratesData = await dbContext.Places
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

        if (ratesData == null) return Result<PlaceRatesDto>.NotFound();

        
        // الحصول على التقييمات + معلومات كل مستخدم
        var ratesQuery = dbContext.Rates
            .Include(x => x.User)
            .Where(r => r.PlaceId == placeId && !string.IsNullOrWhiteSpace(r.Note));
        
        // فلتر الملاحظات
        ratesQuery = filter switch
        {
            CommentFilter.HighestRating => ratesQuery.OrderByDescending(r => r.RateValue),
            CommentFilter.LowestRating => ratesQuery.OrderBy(r => r.RateValue),
            CommentFilter.Earliest => ratesQuery.OrderBy(r => r.CreatedAt),
            CommentFilter.Newest => ratesQuery.OrderByDescending(r => r.CreatedAt),
            _ => ratesQuery.OrderByDescending(r => r.CreatedAt)
        };
            
            var pagedNotes = await ratesQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new UserRate
                {
                    UserName = r.User.UserName!,
                    Rate = r.RateValue,
                    Note = r.Note,
                    CreatedAt = r.CreatedAt,
                    UserImage = r.User.Avatar!
                })
                .ToListAsync();
       
        return Result<PlaceRatesDto>.Success(new PlaceRatesDto
        {
            AverageRating = ratesData.AverageRating,
            NotesCount = ratesData.TotalNotes,
            OneToFiveRating = new OneToFiveRating
            {
                FiveStar = ratesData.FiveStar,
                FourStar = ratesData.FourStar,
                ThreeStar = ratesData.ThreeStar,
                TwoStar = ratesData.TwoStar,
                OneStar = ratesData.OneStar
            },
            Rates = pagedNotes,
        });
    }
}