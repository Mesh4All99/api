
using Application_Layer.Models.RequestDTO.PlaceController;
using Application_Layer.Models.ResponseDTO.PlaceController;

namespace Application_Layer.Services.PlacesManagement;

public class PlaceService(ApplicationDbContext dbContext) : IPlaceService
{
    // بحث عن محل
    public async Task<Result<List<PlaceDto>>> SearchPlaces(string placeName, string? categoryName, string? subCategoryName)
    {
        var query = dbContext.Places
            .Where(x => x.State == PlaceStatus.Active);
        if (!string.IsNullOrWhiteSpace(categoryName))
        {
            query = query.Where(p => p.SubCategory.Category.CategoryName == categoryName);
        }
        else if(!string.IsNullOrWhiteSpace(subCategoryName))
        {
            query = query.Where(x=> x.SubCategory.Name == subCategoryName);
        }
        query.Where(x => x.PlaceName.Contains(placeName));
        var data = await query.Select(x => new PlaceDto
        {
            Id = x.PlaceId,
            Name = x.PlaceName,
            Description = x.Description,
            Email = x.Email,
            State = x.State,
            CategoryName = x.SubCategory.Category.CategoryName,
            CategoryId = x.SubCategory.Category.CategoryId,
            SubCategoryName = x.SubCategory.Name,
            SubCategoryId = x.SubCategoryId,
            CreatedAt = x.CreatedAt,
            OpeningTime = x.OpeningTime,
            ClosingTime = x.ClosingTime,
            UnavailableAt = x.UnavailableAt,
            NearestLandMark = x.Location.NearestLandmark,
            Latitude = x.Location.Latitude,
            Longitude = x.Location.Longitude,
            DistrictName = x.Location.District.Name,
            ImageUrls = x.Images.Select(i => i.ImageUrl).ToList(),
            Contacts = x.Phones.Select(p => p.Number).ToList(),
            AverageRate = x.Rates.Average(v => v.RateValue).ToString("F1"),
            RateCount = x.Rates.Count.ToString()
        }).AsQueryable().AsNoTracking().AsSplitQuery().ToListAsync();
        return Result<List<PlaceDto>>.Success(data);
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
                    CategoryId = p.SubCategory.Category.CategoryId,
                    subCaegoryName = p.SubCategory.Name,
                    SubCategoryId = p.SubCategoryId,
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
                    CategoryId = x.CategoryId,
                    SubCategoryName = x.subCaegoryName,
                    SubCategoryId = x.SubCategoryId,
                    State = x.Status,
                    CreatedAt = x.CreatedAt,
                    OpeningTime = x.OpenTime,
                    ClosingTime = x.CloseTime,
                    UnavailableAt = x.UnavailableAt,
                    NearestLandMark = x.ClosestMark,
                    Latitude = x.Latitude,
                    Longitude = x.Longtitude,
                    DistrictName = x.DistrictName,
                    ImageUrls = x.Images,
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

    public async Task<Result<List<PlaceDto>>> GetAllPlaces(int pageNumber = 1, int pageSize = 10)
    {
        var places = await dbContext.Places.Select(x => new PlaceDto
        {
            Id = x.PlaceId,
            Name = x.PlaceName,
            Description = x.Description,
            Email = x.Email,
            CategoryName = x.SubCategory.Category.CategoryName,
            CategoryId = x.SubCategory.Category.CategoryId,
            SubCategoryName = x.SubCategory.Name,
            SubCategoryId = x.SubCategoryId,
            State = x.State,
            CreatedAt = x.CreatedAt,
            OpeningTime = x.OpeningTime,
            ClosingTime = x.ClosingTime,
            UnavailableAt = x.UnavailableAt,
            NearestLandMark = x.Location.NearestLandmark,
            Longitude = x.Location.Longitude,
            Latitude = x.Location.Latitude,
            DistrictName = x.Location.District.Name,
            ImageUrls = x.Images.Select(i => i.ImageUrl).ToList(),
            Contacts = x.Phones.Select(x => x.Number).ToList(),
            AverageRate = x.Rates.Average(x => x.RateValue).ToString("F2"),
            RateCount = x.Rates.Count.ToString()
        }).Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
        return Result<List<PlaceDto>>.Success(places);
    }

    // دالة تعمل عمل الـRecommendation و الاحدث و الاكثر تقيماً.
    public async Task<Result<List<PlaceDto>>> GetRecommendedPlaces(string? categoryName, int pageNumber, int pageSize,
        PlaceOrderBy orderBy = PlaceOrderBy.HighestRating)
    {
        int minReviews = 5;
        double defaultRating = 3.0;

    // 1. الاستعلام الأساسي والفلترة
    var query = dbContext.Places
        .AsNoTracking()
        .Where(p => p.State == PlaceStatus.Active);

    if (!string.IsNullOrEmpty(categoryName))
    {
        var categoryLower = categoryName.ToLower().Trim();
        query = query.Where(p => p.SubCategory.Category.CategoryName.ToLower().Trim() == categoryLower);
    }

    // 2. (Projection)
    var projectedQuery = query.Select(p => new
    {
        placeId = p.PlaceId,
        PlaceName = p.PlaceName,
        Description = p.Description,
        EmailAddress = p.Email,
        CategoryName = p.SubCategory.Category.CategoryName,
        CategoryId = p.SubCategory.Category.CategoryId,
        SubCategoryName = p.SubCategory.Name,
        SubCategoryId = p.SubCategory.CategoryId,
        State = p.State,
        CreatedAt = p.CreatedAt,
        OpenTime = p.OpeningTime,
        CloseTime = p.ClosingTime,
        UnavailableAt = p.UnavailableAt,
        ClosestMark = p.Location.NearestLandmark,
        Latitude = p.Location.Latitude,
        Longitude = p.Location.Longitude,
        DistrictName = p.Location.District.Name,
        Images = p.Images.Select(i => i.ImageUrl).ToList(),
        Contacts = p.Phones.Select(c => c.Number).ToList(),
        AverageRates = p.Rates.Any() ? p.Rates.Average(r => r.RateValue) : 0,
        RateCount = p.Rates.Count
    });

    // 3. الفلترة على الحسب النوع المطلوب ( الاكثر حداثة، الاكثر تقيماً، المقترح)
    projectedQuery = orderBy switch
    {
        PlaceOrderBy.HighestRating => projectedQuery.OrderByDescending(x => x.AverageRates),
        PlaceOrderBy.Newest => projectedQuery.OrderByDescending(x => x.CreatedAt),
        PlaceOrderBy.Recommended => projectedQuery.OrderByDescending(x => 
            ((x.AverageRates * x.RateCount) + (defaultRating * minReviews)) / (x.RateCount + minReviews)),
        _ => projectedQuery.OrderByDescending(x => x.CreatedAt)
    };

   
    var result = await projectedQuery
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .Select(x => new PlaceDto
        {
            Id = x.placeId,
            Name = x.PlaceName,
            Description = x.Description,
            Email = x.EmailAddress,
            CategoryName = x.CategoryName,
            CategoryId = x.CategoryId,
            SubCategoryName = x.SubCategoryName,
            SubCategoryId = x.SubCategoryId,
            State = x.State,
            CreatedAt = x.CreatedAt,
            OpeningTime = x.OpenTime,
            ClosingTime = x.CloseTime,
            UnavailableAt = x.UnavailableAt,
            NearestLandMark = x.ClosestMark,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            DistrictName = x.DistrictName,
            ImageUrls = x.Images,
            Contacts = x.Contacts,
            AverageRate = x.AverageRates.ToString("F1"),
            RateCount = x.RateCount.ToString()
        }).AsSplitQuery().ToListAsync();

    return Result<List<PlaceDto>>.Success(result);
    }
    
    // الحصول على محلات فئة معينة بالإضافة إلى القدرة على فلترة المحلات عن طريق الفئات الخاصة + فلاتر عامة.
    public async Task<Result<List<PlaceDto>>> GetCategoryPlaces(CategoriesPageRequest model)
    {
        var mainRequest = dbContext.Places
                // الشرط هنا ان تكون حالة المحل مفعل.
            .Where(x => x.State == PlaceStatus.Active)
            .Select(p => new
            {
                ID = p.PlaceId,
                PlaceName = p.PlaceName,
                Description = p.Description,
                EmailAddress = p.Email,
                CategoryName = p.SubCategory.Category.CategoryName,
                CategoryId = p.SubCategory.Category.CategoryId,
                subCaegoryName = p.SubCategory.Name,
                SubCategoryId = p.SubCategory.SubCategoryId,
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
                CategoryId = x.CategoryId,
                SubCategoryName = x.subCaegoryName,
                SubCategoryId = x.SubCategoryId,
                State = x.Status,
                CreatedAt = x.CreatedAt,
                OpeningTime = x.OpenTime,
                ClosingTime = x.CloseTime,
                UnavailableAt = x.UnavailableAt,
                NearestLandMark = x.ClosestMark,
                Latitude = x.Latitude,
                Longitude = x.Longtitude,
                DistrictName = x.DistrictName,
                ImageUrls = x.Images,
                Contacts = x.Contacts,
                AverageRate = x.AverageRates.ToString("F1"),
                RateCount = x.RateCount.ToString()
            }).AsNoTracking().Skip((model.PageNumber -1) * model.PageNumber).Take(model.PageSize).AsSplitQuery().ToListAsync();
        
        return  Result<List<PlaceDto>>.Success(getPlaces);
    }

    public async Task<Result<List<PlaceDto>>> GetCategoryPlacesById(int categoryId, int? subCategoryId, SortingOptions? sortingOptions, int pageNumber =  1, int pageSize = 10)
    {
        var mainRequest = dbContext.Places
                // الشرط هنا ان تكون حالة المحل مفعل.
            .Where(x => x.State == PlaceStatus.Active)
            .Where(x => x.SubCategory.Category.CategoryId == categoryId)
            .Select(p => new
            {
                ID = p.PlaceId,
                PlaceName = p.PlaceName,
                Description = p.Description,
                EmailAddress = p.Email,
                CategoryName = p.SubCategory.Category.CategoryName,
                CategoryId = p.SubCategory.Category.CategoryId,
                SubCategoryName = p.SubCategory.Name,
                subCaegoryId = p.SubCategory.SubCategoryId,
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
        if (subCategoryId != null)
        {
            mainRequest = mainRequest.Where(x => x.subCaegoryId == subCategoryId);
        }
        
        var filterPlaces =  sortingOptions switch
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
                CategoryId = x.CategoryId,
                SubCategoryName = x.SubCategoryName,
                SubCategoryId = x.subCaegoryId,
                State = x.Status,
                CreatedAt = x.CreatedAt,
                OpeningTime = x.OpenTime,
                ClosingTime = x.CloseTime,
                UnavailableAt = x.UnavailableAt,
                NearestLandMark = x.ClosestMark,
                Latitude = x.Latitude,
                Longitude = x.Longtitude,
                DistrictName = x.DistrictName,
                ImageUrls = x.Images,
                Contacts = x.Contacts,
                AverageRate = x.AverageRates.ToString("F1"),
                RateCount = x.RateCount.ToString()
            }).AsNoTracking().Skip((pageNumber -1) * pageNumber).Take(pageSize).AsSplitQuery().ToListAsync();
        
        return  Result<List<PlaceDto>>.Success(getPlaces);
    }

    public async Task<Result<List<PlaceDto>>> GetSubCategoryPlacesById(int subCategoryId, SortingOptions? sortingOptions, int pageNumber =  1, int pageSize = 10)
    {
        var mainRequest = dbContext.Places
                // الشرط هنا ان تكون حالة المحل مفعل.
            .Where(x => x.State == PlaceStatus.Active)
            .Where(x => x.SubCategory.SubCategoryId == subCategoryId)
            .Select(p => new
            {
                ID = p.PlaceId,
                PlaceName = p.PlaceName,
                Description = p.Description,
                EmailAddress = p.Email,
                CategoryName = p.SubCategory.Category.CategoryName,
                CategoryId = p.SubCategory.Category.CategoryId,
                SubCategoryName = p.SubCategory.Name,
                subCaegoryId = p.SubCategory.SubCategoryId,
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
        var filterPlaces =  sortingOptions switch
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
                CategoryId =  x.CategoryId,
                SubCategoryName = x.SubCategoryName,
                SubCategoryId = x.subCaegoryId,
                State = x.Status,
                CreatedAt = x.CreatedAt,
                OpeningTime = x.OpenTime,
                ClosingTime = x.CloseTime,
                UnavailableAt = x.UnavailableAt,
                NearestLandMark = x.ClosestMark,
                Latitude = x.Latitude,
                Longitude = x.Longtitude,
                DistrictName = x.DistrictName,
                ImageUrls = x.Images,
                Contacts = x.Contacts,
                AverageRate = x.AverageRates.ToString("F1"),
                RateCount = x.RateCount.ToString()
            }).AsNoTracking().Skip((pageNumber -1) * pageNumber).Take(pageSize).AsSplitQuery().ToListAsync();
        
        return  Result<List<PlaceDto>>.Success(getPlaces);
    }

    public async Task<Result<PlaceRatesDto>> RatesAndCount(int placeId, PlaceFilter? filter, int pageNumber = 1, int pageSize = 10)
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
