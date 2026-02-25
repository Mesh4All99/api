using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Entities;

namespace Application_Layer.Services;

public interface IPlaceService
{
    Task<List<PlaceDto>?> GetPlacesAsync(string placeName);
    Task<List<PlaceDto>?> RecommendedPlacesAsync(PlaceFilterParameters model);
    Task<List<PlaceDto>?> HighestRatingPlacesAsync(PlaceFilterParameters model);
    Task<List<PlaceDto>?> NewestPlacesAsync(PlaceFilterParameters model);
}