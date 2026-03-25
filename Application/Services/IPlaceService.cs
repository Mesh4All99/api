using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Ardalis.Result;
using Domain_Layer.Enums;

namespace Application_Layer.Services;

public interface IPlaceService
{
    Task<Result<List<PlaceDto>>> SearchPlaces(string searchString);
    
    Task<Result<PlaceDto>> SearchPlaceById(int placeId);
    
    Task<Result<List<PlaceDto>>> RecommendedPlacesAsync(string? categoryName, int pageNumber, int pageSize);
    
    Task<Result<List<PlaceDto>>> HighestRatingPlacesAsync(string? categoryName, int pageNumber, int pageSize);
    
    Task<Result<List<PlaceDto>>> NewestPlacesAsync(string? categoryName,int pageNumber, int pageSize);
    
    Task<Result<List<PlaceDto>>> GetCategoryPlaces(CategoriesPageRequest model);
    
    Task<Result<PlaceRatesDto>> RatesAndCountTab(int placeId, PlaceFilter? filter, int pageNumber, int pageSize);
    Task<Result<List<UserRate>>> RatesAndReactions(int placeId, int pageNumber, int pageSize);
}