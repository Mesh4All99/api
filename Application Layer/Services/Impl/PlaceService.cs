using Application_Layer.MappingProfile;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class PlaceService
{
    private readonly ApplicationDbContext _dbContext;

    public PlaceService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<List<PlaceDto>?> GetPlacesAsync(string placeName)
    {
        if (string.IsNullOrEmpty(placeName))
        {
            return await _dbContext.PlaceDetails
                .AsNoTracking()
                .Include(x => x.Place)
                .Where(x => x.Place!.State == PlaceStatus.Active)
                .Where(x => x.PlaceName.Contains(placeName))
                .AsSplitQuery()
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
    

    public async Task<List<PlaceDto>?> RecommendedPlacesAsync(PlaceFilterParameters model)
    {
        int minReviews = 5; // الحد الأدنى للتقيمات ليعتبر المحل "موثوق"
        double defaultRating = 3.0; // التقييم الافتراضي للمحلات التي ليس لها تقييمات

        var query = _dbContext.Places
            .AsNoTracking()
            .Where(p => p.State == PlaceStatus.Active)
            .Select(p => new
            {
                p.PlaceDetails!.PlaceName,
                p.PlaceDetails.Type,
                p.PlaceDetails.Address,
                ImageUrl = p.PlaceDetails.Images!.Select(x => x.ImageUrl).FirstOrDefault(),
                RatingCount = p.Rates.Count,
                AverageRating = p.Rates.Any() ? p.Rates.Average(r => r.RateValue) : defaultRating,
                p.CreatedAt,
            })
            .Select(x => new PlaceDto()
            {
                Name = x.PlaceName,
                ImageUrl = x.ImageUrl,
                Type = x.Type,
                Address = x.Address,
                CreatedAt =  x.CreatedAt,
                AverageRating = x.AverageRating,
                TotalReviews = x.RatingCount,
                Score = (x.AverageRating * x.RatingCount + defaultRating * minReviews)
                        / (x.RatingCount + minReviews)
            })
            .Skip((model.PageNumber - 1) * model.PageSize)
            .Take(model.PageSize)
            .OrderByDescending(dto => dto.Score)
            .AsQueryable();
        if (model.CategoryName != null)
        {
            query = query.Where(x => x.Type == model.CategoryName);
        }
        else if (model.SortingOptions.Count > 0)
        {
            foreach (var option in model.SortingOptions)
            {
                switch (option)
                {
                    case SortingOptions.HighestRating:
                        query = query.OrderByDescending(x => x.AverageRating);
                        break;
                    case SortingOptions.MostReviewed:
                        query = query.OrderByDescending(x => x.TotalReviews);
                        break;
                    case SortingOptions.Newest:
                        query = query.OrderByDescending(x => x.CreatedAt);
                        break;
                }
            }
        }
        return  await query.ToListAsync();
    }

    public async Task<List<PlaceDto>?> HighestRatingPlacesAsync(int pageNumber = 1, int count = 10)
    {
        var result = await _dbContext.PlaceDetails
            .Include(x => x.Place)
            .Where(x => x.Place!.State == PlaceStatus.Active)
            .Skip((pageNumber - 1) * count)
            .Take(count)
            .OrderByDescending(x => x.Place!.Rates.Average(r => r.RateValue))
            .ToListAsync();
        
        return result.Select(x => x.MapToPlaceDto()).ToList();
    }

    public async Task<List<PlaceDto>?> NewestPlacesAsync(int pageNumber = 1, int count = 10)
    {
        var result = await _dbContext.PlaceDetails
            .Include(x => x.Place)
            .Where(x => x.Place!.State == PlaceStatus.Active)
            .Skip((pageNumber - 1) * count)
            .Take(count)
            .OrderByDescending(x=> x.Place!.CreatedAt)
            .ToListAsync();
        
        return result.Select(x => x.MapToPlaceDto()).ToList();
    }
}