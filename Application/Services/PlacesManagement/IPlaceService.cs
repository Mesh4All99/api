
using Application_Layer.Models.RequestDTO.PlaceController;

namespace Application_Layer.Services.PlacesManagement;

public interface IPlaceService
{
    Task<Result<List<PlaceDto>>> SearchPlaces(string searchString);
    
    Task<Result<PlaceDto>> SearchPlaceById(int placeId);
    
    Task<Result<List<PlaceDto>>> GetRecommendedPlaces(string? categoryName, int pageNumber, int pageSize, PlaceOrderBy orderBy = PlaceOrderBy.HighestRating); 
    
    Task<Result<List<PlaceDto>>> GetCategoryPlaces(CategoriesPageRequest model);
    
    Task<Result<PlaceRatesDto>> RatesAndCount(int placeId, PlaceFilter? filter, int pageNumber, int pageSize);
    Task<Result<List<UserRate>>> RatesAndReactions(int placeId, int pageNumber, int pageSize);
}
