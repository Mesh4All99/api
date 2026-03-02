using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Enums;

namespace Application_Layer.Services;

public interface IPlaceService
{
    Task<ApiResult<List<MainPagePlacesDto>>> SearchPlaces(string placeName);
    
    Task<ApiResult<List<MainPagePlacesDto>>> RecommendedPlacesAsync(string? categoryName, int pageNumber, int pageSize);
    
    Task<ApiResult<List<MainPagePlacesDto>>> HighestRatingPlacesAsync(string? categoryName,int pageNumber, int pageSize);
    
    Task<ApiResult<List<MainPagePlacesDto>>> NewestPlacesAsync(string? categoryName,int pageNumber, int pageSize);
    
    Task<ApiResult<List<CategoriesPageDto>>> GetCategoryPlacesWithFilter(CategoriesPageRequest model);
    
    Task<ApiResult<PlaceDetailedDto>> GetPlaceBasicInfo(int placeId);
    
    Task<ApiResult<RatesDto>> RatesAndCountTab(int placeId, CommentFilter? filter, int page, int pageSize);
}