using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;

namespace Application_Layer.Services;

public interface IPlaceService
{
    Task<List<MainPagePlacesDto>?> GetPlacesAsync(string placeName);
    Task<List<MainPagePlacesDto>?> RecommendedPlacesAsync(MainPageRequest model);
    Task<List<MainPagePlacesDto>?> HighestRatingPlacesAsync(MainPageRequest model);
    Task<List<MainPagePlacesDto>?> NewestPlacesAsync(MainPageRequest model);
    Task<List<CategoriesPageDto>?> GetPlaces(CategoriesPageRequest model);
}