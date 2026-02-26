using Application_Layer.MappingProfile;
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
    public async Task<List<MainPagePlacesDto>?> GetPlacesAsync(string placeName)
    {
        if (!string.IsNullOrEmpty(placeName))
        {
            return await _dbContext.PlaceDetails
                .AsNoTracking()
                .Include(x => x.Place)
                .AsSplitQuery()
                .Where(x => x.Place!.State == PlaceStatus.Active)
                .Where(x => x.PlaceName.Contains(placeName))
                .Select(x => x.MapToPlaceDto())
                .ToListAsync();
        }
        return await _dbContext.PlaceDetails
            .AsNoTracking()
            .Include(x => x.Place)
            .Where(x => x.Place!.State == PlaceStatus.Active)
            .AsSplitQuery()
            .Select(x => x.MapToPlaceDto())
            .ToListAsync();
    }
    public async Task<List<MainPagePlacesDto>?> RecommendedPlacesAsync(MainPageRequest model)
{
    int minReviews = 5;
    double defaultRating = 3.0;

    var query = _dbContext.Places
        .AsNoTracking()
        .Where(p => p.State == PlaceStatus.Active);

    if (!string.IsNullOrEmpty(model.CategoryName))
    {
        query = query.Where(p => p.PlaceDetails!.Type.ToLower().Contains(model.CategoryName.ToLower()));
    }
    
    var secondQuery = query.Select(p => new
    {
        p.PlaceDetails!.PlaceName,
        p.PlaceDetails.Type,
        p.PlaceDetails.Address,
        ImageUrl = p.PlaceDetails.Images!.Select(x => x.ImageUrl).FirstOrDefault(),
        RatingCount = p.Rates.Count,
        AverageRating = p.Rates.Any() ? p.Rates.Average(r => r.RateValue) : defaultRating,
        p.CreatedAt
    }).Select(x => new 
    {
        x.PlaceName, x.ImageUrl, x.Type, x.Address, x.CreatedAt, x.AverageRating, x.RatingCount,
        Score = (x.AverageRating * x.RatingCount + defaultRating * minReviews) 
                / (x.RatingCount + minReviews)
    });
    return await secondQuery
        .Skip((model.PageNumber - 1) * model.PageSize)
        .Take(model.PageSize)
        .Select(x => new MainPagePlacesDto
        {
            Name = x.PlaceName,
            Type = x.Type,
            Address = x.Address,
            ImageUrl = x.ImageUrl,
            AverageRating = x.AverageRating,
            Score = x.Score,
            TotalReviews = x.RatingCount,
        }).ToListAsync();
}
    public async Task<List<MainPagePlacesDto>?> HighestRatingPlacesAsync(MainPageRequest model)
    {
        return await _dbContext.PlaceDetails
            .Include(x => x.Place)
            .Where(x => x.Place!.State == PlaceStatus.Active)
            .OrderByDescending(x => x.Place!.Rates.Average(r => r.RateValue))
            .Skip((model.PageNumber - 1) * model.PageSize)
            .Take(model.PageSize)
            .Select(x => x.MapToPlaceDto())
            .ToListAsync();
    }
    public async Task<List<MainPagePlacesDto>?> NewestPlacesAsync(MainPageRequest model)
    {
        return await _dbContext.PlaceDetails
            .Include(x => x.Place)
            .Where(x => x.Place!.State == PlaceStatus.Active)
            .OrderByDescending(x=> x.Place!.CreatedAt)
            .Skip((model.PageNumber - 1) * model.PageSize)
            .Take(model.PageSize)
            .Select(x => x.MapToPlaceDto())
            .ToListAsync();
    }

    public async Task<List<CategoriesPageDto>?> GetPlaces(CategoriesPageRequest model)
    {
        var query = _dbContext.PlaceDetails.Include(x => x.Place)
            .AsNoTracking()
            .AsSplitQuery()
            .Where(x=> x.CategoryId == model.CategoryId && x.Place!.State == PlaceStatus.Active )
            .AsQueryable();
        if (model.SubCategoryId.HasValue){query = query.Where(x => x.SubCategoryId == model.SubCategoryId);}

        if (model.SortingOptions.HasValue)
        {
            var result = model.SortingOptions switch
            {
                SortingOptions.HighestRating => query.OrderByDescending(x => x.Place!.Rates.Average(r => r.RateValue)),
                SortingOptions.MostReviewed => query.OrderByDescending(x => x.Place!.Rates.Count),
                SortingOptions.Newest => query.OrderByDescending(x => x.Place!.CreatedAt)
            };
            return await result.Select(x => x.MapToCategoriesPageRequest()).ToListAsync();
        }
        return await query.Select(x => x.MapToCategoriesPageRequest()).ToListAsync();
    }
}