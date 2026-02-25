using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Entities;

namespace Application_Layer.Services;

public interface IPlaceService
{
    Task<List<PlaceDto>?> GetPlacesAsync();
    Task<List<PlaceDto>?> RecommendedPlacesAsync(int pageNumber = 1,int count = 10);
    Task<List<PlaceDto>?> HighestRatingPlacesAsync(int pageNumber = 1,int count = 10);
    Task<List<PlaceDto>?> NewestPlacesAsync(int pageNumber = 1,int count = 10);
}