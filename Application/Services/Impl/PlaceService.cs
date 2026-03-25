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
    public async Task<Result<List<PlaceDto>>> SearchPlaces(string searchString)
    {
        var query = await dbContext.Places
            .Where(x => x.State == PlaceStatus.Active)
            .Where(x => x.PlaceName.ToLower().Trim().Contains(searchString.ToLower().Trim()))
            .Select(x => new PlaceDto
            {
                Id = x.PlaceId,
                Name = x.PlaceName,
                Description = x.Description,
                Email = x.Email,
                State = x.State,
                CategoryName = x.SubCategory.Category.CategoryName,
                SubCategoryName = x.SubCategory.Name,
                CreatedAt = x.CreatedAt,
                OpeningTime = x.OpeningTime,
                ClosingTime = x.ClosingTime,
                UnavailableAt = x.UnavailableAt,
                NearestLandMark = x.Location.NearestLandmark,
                Latitude = x.Location.Latitude,
                Longitude = x.Location.Longitude,
                DistrictName = x.Location.District.Name,
                ImageUrl = x.Images.Select(i =>i.ImageUrl).ToList(),
                Contacts = x.Phones.Select(p => p.Number).ToList(),
                AverageRate = x.Rates.Average(v => v.RateValue).ToString("F1"),
                RateCount = x.Rates.Count.ToString()
                
            })
            .AsNoTracking()
            .AsSplitQuery()
            .ToListAsync();
        return Result<List<PlaceDto>>.Success(query);
    }
    
    public async Task<Result<PlaceDto>> SearchPlaceById(int placeId)
    {
        {
            var mainQuery = await dbContext.Places.AsNoTracking()
                .Where(p => p.State == PlaceStatus.Active)
                .Select(p => new
                {
                    ID = p.PlaceId,
                    PlaceName = p.PlaceName,
                    Description = p.Description,
                    EmailAddress = p.Email,
                    CategoryName = p.SubCategory.Category.CategoryName,
                    subCaegoryName = p.SubCategory.Name,
                    Status = p.State,
                    CreatedAt = p.CreatedAt,
                    OpenTime = p.OpeningTime,
                    CloseTime = p.ClosingTime,
                    UnavailableAt = p.UnavailableAt,
                    ClosestMark = p.Location.NearestLandmark,
                    Latitude = p.Location.Latitude,
                    Longtitude = p.Location.Longitude,
                    DistrictName = p.Location.District.Name,
                    Images = p.Images.Select(i => i.ImageUrl).ToList(),
                    Contacts = p.Phones.Select(c => c.Number).ToList(),
                    AverageRates = p.Rates.Average(r => r.RateValue),
                    RateCount = p.Rates.Count
                })
                .Select(x => new PlaceDto
                {
                    Id = x.ID,
                    Name = x.PlaceName,
                    Description = x.Description,
                    Email = x.EmailAddress,
                    CategoryName = x.CategoryName,
                    SubCategoryName = x.subCaegoryName,
                    State = x.Status,
                    CreatedAt = x.CreatedAt,
                    OpeningTime = x.OpenTime,
                    ClosingTime = x.CloseTime,
                    UnavailableAt = x.UnavailableAt,
                    NearestLandMark = x.ClosestMark,
                    Latitude = x.Latitude,
                    Longitude = x.Longtitude,
                    DistrictName = x.DistrictName,
                    ImageUrl = x.Images,
                    Contacts = x.Contacts,
                    AverageRate = x.AverageRates.ToString("F1"),
                    RateCount = x.RateCount.ToString()
                }).AsQueryable()
                .FirstOrDefaultAsync(x => x.Id == placeId);
            if (mainQuery == null)
            {
                return Result<PlaceDto>.NotFound();
            }

            return Result<PlaceDto>.Success(mainQuery);
        }
    }

    public async Task<Result<List<PlaceDto>>> RecommendedPlacesAsync(string? categoryName, int pageNumber, int pageSize)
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
            ID = p.PlaceId,
            PlaceName = p.PlaceName,
            Description = p.Description,
            EmailAddress = p.Email,
            CategoryName = p.SubCategory.Category.CategoryName,
            subCaegoryName = p.SubCategory.Name,
            Status = p.State,
            CreatedAt = p.CreatedAt,
            OpenTime = p.OpeningTime,
            CloseTime = p.ClosingTime,
            UnavailableAt = p.UnavailableAt,
            ClosestMark = p.Location.NearestLandmark,
            Latitude = p.Location.Latitude,
            Longtitude = p.Location.Longitude,
            DistrictName = p.Location.District.Name,
            Images = p.Images.Select(i => i.ImageUrl).ToList(),
            Contacts = p.Phones.Select(c => c.Number).ToList(),
            AverageRates = p.Rates.Average(r => r.RateValue),
            RateCount = p.Rates.Count
        }).Select(x => new
        {
            x.ID,x.PlaceName,x.Description,x.EmailAddress,x.CategoryName,x.subCaegoryName,
            x.Status,x.CreatedAt,x.OpenTime,x.CloseTime,
            x.UnavailableAt,x.ClosestMark,x.Latitude,x.Longtitude
            , x.DistrictName, x.Images,x.Contacts,x.AverageRates,x.RateCount,
            Score = (x.AverageRates * x.RateCount + defaultRating * minReviews)
                    / (x.RateCount + minReviews)
        }).OrderByDescending(x=>x.Score);

        var final = await secondQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new PlaceDto
            {
                Id = x.ID,
                Name = x.PlaceName,
                Description = x.Description,
                Email = x.EmailAddress,
                CategoryName = x.CategoryName,
                SubCategoryName = x.subCaegoryName,
                State = x.Status,
                CreatedAt = x.CreatedAt,
                OpeningTime = x.OpenTime,
                ClosingTime = x.CloseTime,
                UnavailableAt = x.UnavailableAt,
                NearestLandMark = x.ClosestMark,
                Latitude = x.Latitude,
                Longitude = x.Longtitude,
                DistrictName = x.DistrictName,
                ImageUrl = x.Images,
                Contacts = x.Contacts,
                AverageRate = x.AverageRates.ToString("F1"),
                RateCount = x.RateCount.ToString()
            }).AsQueryable().ToListAsync();
        return Result<List<PlaceDto>>.Success(final);
    }

    // الأعلى تقيماً
    public async Task<Result<List<PlaceDto>>> HighestRatingPlacesAsync(string? categoryName, int pageNumber = 1,
        int pageSize = 10)
    {
        var mainQuery = dbContext.Places
            .AsNoTracking()
            .Where(p => p.State == PlaceStatus.Active);

        if (!string.IsNullOrEmpty(categoryName))
        {
            mainQuery = mainQuery.Where(p =>
                p.SubCategory.Category.CategoryName.ToLower().Trim() == categoryName.ToLower().Trim());
        }

        var secondQuery = mainQuery.Select(p => new
        {
            ID = p.PlaceId,
            PlaceName = p.PlaceName,
            Description = p.Description,
            EmailAddress = p.Email,
            CategoryName = p.SubCategory.Category.CategoryName,
            subCaegoryName = p.SubCategory.Name,
            Status = p.State,
            CreatedAt = p.CreatedAt,
            OpenTime = p.OpeningTime,
            CloseTime = p.ClosingTime,
            UnavailableAt = p.UnavailableAt,
            ClosestMark = p.Location.NearestLandmark,
            Latitude = p.Location.Latitude,
            Longtitude = p.Location.Longitude,
            DistrictName = p.Location.District.Name,
            Images = p.Images.Select(i => i.ImageUrl).ToList(),
            Contacts = p.Phones.Select(c => c.Number).ToList(),
            AverageRates = p.Rates.Average(r => r.RateValue),
            RateCount = p.Rates.Count
        });
        return Result<List<PlaceDto>>.Success(await secondQuery
            .OrderByDescending(x => x.AverageRates)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new PlaceDto
            {
                Id = x.ID,
                Name = x.PlaceName,
                Description = x.Description,
                Email = x.EmailAddress,
                CategoryName = x.CategoryName,
                SubCategoryName = x.subCaegoryName,
                State = x.Status,
                CreatedAt = x.CreatedAt,
                OpeningTime = x.OpenTime,
                ClosingTime = x.CloseTime,
                UnavailableAt = x.UnavailableAt,
                NearestLandMark = x.ClosestMark,
                Latitude = x.Latitude,
                Longitude = x.Longtitude,
                DistrictName = x.DistrictName,
                ImageUrl = x.Images,
                Contacts = x.Contacts,
                AverageRate = x.AverageRates.ToString("F1"),
                RateCount = x.RateCount.ToString()
            }).AsQueryable().ToListAsync()
        );
    }

    // المحلات الاجدد
    public async Task<Result<List<PlaceDto>>> NewestPlacesAsync(string? categoryName, int pageNumber = 10,
        int pageSize = 10)
    {
        var mainQuery = dbContext.Places
            .AsNoTracking()
            .Where(p => p.State == PlaceStatus.Active);

        if (!string.IsNullOrEmpty(categoryName))
        {
            mainQuery = mainQuery.Where(p =>
                p.SubCategory.Category.CategoryName.ToLower().Trim() == categoryName.ToLower().Trim());
        }

        var secondQuery = mainQuery.Select(p => new
        {
            ID = p.PlaceId,
            PlaceName = p.PlaceName,
            Description = p.Description,
            EmailAddress = p.Email,
            CategoryName = p.SubCategory.Category.CategoryName,
            subCaegoryName = p.SubCategory.Name,
            Status = p.State,
            CreatedAt = p.CreatedAt,
            OpenTime = p.OpeningTime,
            CloseTime = p.ClosingTime,
            UnavailableAt = p.UnavailableAt,
            ClosestMark = p.Location.NearestLandmark,
            Latitude = p.Location.Latitude,
            Longtitude = p.Location.Longitude,
            DistrictName = p.Location.District.Name,
            Images = p.Images.Select(i => i.ImageUrl).ToList(),
            Contacts = p.Phones.Select(c => c.Number).ToList(),
            AverageRates = p.Rates.Average(r => r.RateValue),
            RateCount = p.Rates.Count
        });
        return Result<List<PlaceDto>>.Success(await secondQuery
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new PlaceDto
            {
                Id = x.ID,
                Name = x.PlaceName,
                Description = x.Description,
                Email = x.EmailAddress,
                CategoryName = x.CategoryName,
                SubCategoryName = x.subCaegoryName,
                State = x.Status,
                CreatedAt = x.CreatedAt,
                OpeningTime = x.OpenTime,
                ClosingTime = x.CloseTime,
                UnavailableAt = x.UnavailableAt,
                NearestLandMark = x.ClosestMark,
                Latitude = x.Latitude,
                Longitude = x.Longtitude,
                DistrictName = x.DistrictName,
                ImageUrl = x.Images,
                Contacts = x.Contacts,
                AverageRate = x.AverageRates.ToString("F1"),
                RateCount = x.RateCount.ToString()
            }).AsQueryable().ToListAsync()
        );
    }
    // الحصول على محلات فئة معينة بالإضافة إلى القدرة على فلترة المحلات عن طريق الفئات الخاصة + فلاتر عامة.
    public async Task<Result<List<PlaceDto>>> GetCategoryPlaces(CategoriesPageRequest model)
    {
        var mainRequest = dbContext.Places
            .Where(x => x.State == PlaceStatus.Active)
            .Select(p => new
            {
                ID = p.PlaceId,
                PlaceName = p.PlaceName,
                Description = p.Description,
                EmailAddress = p.Email,
                CategoryName = p.SubCategory.Category.CategoryName,
                subCaegoryName = p.SubCategory.Name,
                Status = p.State,
                CreatedAt = p.CreatedAt,
                OpenTime = p.OpeningTime,
                CloseTime = p.ClosingTime,
                UnavailableAt = p.UnavailableAt,
                ClosestMark = p.Location.NearestLandmark,
                Latitude = p.Location.Latitude,
                Longtitude = p.Location.Longitude,
                DistrictName = p.Location.District.Name,
                Images = p.Images.Select(i => i.ImageUrl).ToList(),
                Contacts = p.Phones.Select(c => c.Number).ToList(),
                AverageRates = p.Rates.Average(r => r.RateValue),
                RateCount = p.Rates.Count
            });
        
        if (!string.IsNullOrWhiteSpace(model.CategoryName))
        {
            mainRequest = mainRequest.Where(x => x.CategoryName.ToLower().Trim() == model.CategoryName.ToLower().Trim());
        }

        if (!string.IsNullOrWhiteSpace(model.SubCategoryName))
        {
            mainRequest = mainRequest
                .Where(x => x.subCaegoryName.ToLower().Trim() == model.SubCategoryName!.ToLower().Trim());
        }
        
        var filterPlaces =  model.SortingOptions switch
        {
            SortingOptions.LowestRating => mainRequest.OrderBy(x => x.AverageRates),
            SortingOptions.MostReviewed => mainRequest.OrderByDescending(x => x.RateCount),
            SortingOptions.LeastReviewed => mainRequest.OrderBy(x => x.RateCount),
            SortingOptions.Newest => mainRequest.OrderByDescending(x => x.CreatedAt),
            SortingOptions.Earliest => mainRequest.OrderBy(x => x.CreatedAt),
            _ => mainRequest.OrderByDescending(x => x.AverageRates)
        };

        var getPlaces = await filterPlaces
            .Select(x => new PlaceDto
            {
                Id = x.ID,
                Name = x.PlaceName,
                Description = x.Description,
                Email = x.EmailAddress,
                CategoryName = x.CategoryName,
                SubCategoryName = x.subCaegoryName,
                State = x.Status,
                CreatedAt = x.CreatedAt,
                OpeningTime = x.OpenTime,
                ClosingTime = x.CloseTime,
                UnavailableAt = x.UnavailableAt,
                NearestLandMark = x.ClosestMark,
                Latitude = x.Latitude,
                Longitude = x.Longtitude,
                DistrictName = x.DistrictName,
                ImageUrl = x.Images,
                Contacts = x.Contacts,
                AverageRate = x.AverageRates.ToString("F1"),
                RateCount = x.RateCount.ToString()
            }).AsNoTracking().Skip((model.PageNumber -1) * model.PageNumber).Take(model.PageSize).ToListAsync();
        
        return  Result<List<PlaceDto>>.Success(getPlaces);
    }

    public async Task<Result<PlaceRatesDto>> RatesAndCountTab(int placeId, PlaceFilter? filter, int pageNumber = 1, int pageSize = 10)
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
        var ratesQuery = dbContext.Reviews
            .Include(x => x.User)
            .Where(r => r.PlaceId == placeId && !string.IsNullOrWhiteSpace(r.Note));
        
        // فلتر الملاحظات
        ratesQuery = filter switch
        {
            PlaceFilter.HighestRating => ratesQuery.OrderByDescending(r => r.RateValue),
            PlaceFilter.LowestRating => ratesQuery.OrderBy(r => r.RateValue),
            PlaceFilter.Earliest => ratesQuery.OrderBy(r => r.CreatedAt),
            PlaceFilter.Newest => ratesQuery.OrderByDescending(r => r.CreatedAt),
            _ => ratesQuery.OrderByDescending(r => r.CreatedAt)
        };
        var pagedNotes = await ratesQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new UserRate
            {
                UserName = r.User.UserName!,
                UserImage = r.User.Avatar!,
                CreatedAt = r.CreatedAt,
                Rate = r.RateValue,
                Note = r.Note,
                Likes = r.ReviewReactions.Count(x => x.Type == ReactionType.Like),
                Dislikes = r.ReviewReactions.Count(x => x.Type == ReactionType.Dislike),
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

    public async Task<Result<List<UserRate>>> RatesAndReactions(int placeId, int pageNumber, int pageSize)
    {
        var placeRates = dbContext.Reviews
            .Include(x => x.User)
            .Where(r => r.PlaceId == placeId && !string.IsNullOrWhiteSpace(r.Note))
            .Select(p => new UserRate
            {
                UserName = p.User.UserName!,
                UserImage = p.User.Avatar!,
                CreatedAt = p.CreatedAt,
                Rate = p.RateValue,
                Note = p.Note,
                Likes = p.ReviewReactions.Count(x => x.Type == ReactionType.Like),
                Dislikes = p.ReviewReactions.Count(x => x.Type == ReactionType.Dislike),
            }).Skip((pageNumber - 1) * pageSize).Take(pageSize);
        return Result<List<UserRate>>.Success(await placeRates.ToListAsync());
    }
}