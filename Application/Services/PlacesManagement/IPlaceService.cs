
using Application_Layer.Models.RequestDTO.PlaceController;
using Application_Layer.Models.ResponseDTO.PlaceController;

namespace Application_Layer.Services.PlacesManagement;

public interface IPlaceService
{
    Task<Result<List<PlaceDto>>> SearchPlaces(string placeName, string? categoryName, string? subCategoryName);
    
    Task<Result<PlaceDto>> SearchPlaceById(int placeId);
    Task<Result<List<PlaceDto>>> GetAllPlaces(int pageNumber = 1, int pageSize = 10);
    
    Task<Result<List<PlaceDto>>> GetRecommendedPlaces(string? categoryName, int pageNumber, int pageSize, PlaceOrderBy orderBy = PlaceOrderBy.HighestRating); 
    
    Task<Result<List<PlaceDto>>> GetCategoryPlaces(CategoriesPageRequest model);
    Task<Result<List<PlaceDto>>> GetCategoryPlacesById(int categoryId, int? subCategoryId, SortingOptions? sortingOptions, int pageNumber =  1, int pageSize = 10);
    Task<Result<List<PlaceDto>>> GetSubCategoryPlacesById(int subCategoryId, SortingOptions? sortingOptions, int pageNumber =  1, int pageSize = 10);
    
    Task<Result<PlaceRatesDto>> RatesAndCount(int placeId, PlaceFilter? filter, int pageNumber, int pageSize);
    Task<Result<List<UserRate>>> RatesAndReactions(int placeId, int pageNumber, int pageSize);
}
