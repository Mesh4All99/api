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
    // بحث عن محلات
    public async Task<List<PlaceDto>?> GetPlacesAsync(string placeName)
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
    // اقتراح محال
    public async Task<List<PlaceDto>?> RecommendedPlacesAsync(PlaceFilterParameters model)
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
    // قابل للحذف
    if (model.SortingOptions.Count > 0)
    {
        foreach (var option in model.SortingOptions)
        {
            secondQuery = option switch
            {
                SortingOptions.HighestRating => secondQuery.OrderByDescending(x=> x.Score).ThenByDescending(x => x.AverageRating),
                SortingOptions.MostReviewed => secondQuery.OrderByDescending(x=>x.Score).ThenByDescending(x => x.RatingCount),
                SortingOptions.Newest => secondQuery.OrderByDescending(x=>x.Score).ThenByDescending(x => x.CreatedAt),
            };
        }
    }
    //
    
    return await secondQuery
        .Skip((model.PageNumber - 1) * model.PageSize)
        .Take(model.PageSize)
        .Select(x => new PlaceDto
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
    // الاكثر تقيماً
    public async Task<List<PlaceDto>?> HighestRatingPlacesAsync(PlaceFilterParameters model)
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
    // الاحدث
    public async Task<List<PlaceDto>?> NewestPlacesAsync(PlaceFilterParameters model)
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
}