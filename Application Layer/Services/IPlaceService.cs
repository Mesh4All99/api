using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;

namespace Application_Layer.Services;

public interface IPlaceService
{
    Task<List<MainPagePlacesDto>?> GetPlacesAsync(string placeName);
    Task<List<MainPagePlacesDto>?> RecommendedPlacesAsync(int pageNumber, int pageSize, string? categoryName);
    Task<List<MainPagePlacesDto>?> HighestRatingPlacesAsync(int pageNumber, int pageSize);
    Task<List<MainPagePlacesDto>?> NewestPlacesAsync(int pageNumber, int pageSize);
    Task<List<CategoriesPageDto>?> GetPlacesAsync(CategoriesPageRequest model);
}