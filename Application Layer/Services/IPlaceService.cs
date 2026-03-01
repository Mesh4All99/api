using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Enums;

namespace Application_Layer.Services;

public interface IPlaceService
{
    Task<List<MainPagePlacesDto>?> SearchPlace(string placeName);
    Task<List<MainPagePlacesDto>?> RecommendedPlacesAsync(int pageNumber, int pageSize, string? categoryName);
    Task<List<MainPagePlacesDto>?> HighestRatingPlacesAsync(int pageNumber, int pageSize);
    Task<List<MainPagePlacesDto>?> NewestPlacesAsync(int pageNumber, int pageSize);
    Task<List<CategoriesPageDto>?> GetCategoryPlacesWithFilter(CategoriesPageRequest model);
    Task<PlaceDetailedDto?> GetPlaceBasicInfo(int placeId);
    Task<RatesDto?> RatesAndCountTab(int placeId,CommentFilter? filter, int page, int pageSize);
}