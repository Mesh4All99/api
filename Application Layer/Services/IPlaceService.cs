using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Ardalis.Result;
using Domain_Layer.Enums;

namespace Application_Layer.Services;

public interface IPlaceService
{
    Task<Result<List<MainPage>>> SearchPlaces(string searchString);
    
    Task<Result<DetailsOfPlaceSectionDto>> GetPlaceBasicInfo(int placeId);
    
    Task<Result<List<MainPage>>> RecommendedPlacesAsync(string? categoryName, int pageNumber, int pageSize);
    
    Task<Result<List<MainPage>>> HighestRatingPlacesAsync(string? categoryName, int pageNumber, int pageSize);
    
    Task<Result<List<MainPage>>> NewestPlacesAsync(string? categoryName,int pageNumber, int pageSize);
    
    Task<Result<List<CategoryPageDto>>> GetCategoryPlaces(CategoriesPageRequest model);
    
    
    Task<Result<PlaceRatesDto>> RatesAndCountTab(int placeId, CommentFilter? filter, int pageNumber, int pageSize);
}