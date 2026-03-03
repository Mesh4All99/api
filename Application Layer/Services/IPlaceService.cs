using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Enums;

namespace Application_Layer.Services;

public interface IPlaceService
{
    Task<ApiResult<List<MainPage>>> SearchPlaces(string searchQuery);
    
    Task<ApiResult<List<MainPage>>> RecommendedPlacesAsync(string? categoryName, int pageNumber, int pageSize);
    
    Task<ApiResult<List<MainPage>>> HighestRatingPlacesAsync(string? categoryName,int pageNumber, int pageSize);
    
    Task<ApiResult<List<MainPage>>> NewestPlacesAsync(string? categoryName,int pageNumber, int pageSize);
    
    Task<ApiResult<List<CategoriesPageDto>>> GetCategoryPlacesWithFilter(CategoriesPageRequest model);
    
    Task<ApiResult<DetailsOfPlaceSectionDto>> GetPlaceBasicInfo(int placeId);
    
    Task<ApiResult<RatesDto>> RatesAndCountTab(int placeId, CommentFilter? filter, int page, int pageSize);
}