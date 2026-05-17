
using Application_Layer.Models.RequestDTO.PlaceController;
using Application_Layer.Models.ResponseDTO.PlaceController;
using Application_Layer.Services.PlacesManagement;

namespace WebAPI.Controllers.Customer;

[ApiController]
public class PlaceController(IPlaceService placeService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.SearchPlaces)]
    public async Task<Result<List<PlaceDto>>> SearchPlaces(string placeName, string? categoryName, string? subCategoryName)
    {
        return await placeService.SearchPlaces(placeName, categoryName, subCategoryName);
    }
    
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.SearchPlaceById)]
    public async Task<Result<PlaceDto>> SearchPlaceById(int placeId)
    {
        return await placeService.SearchPlaceById(placeId);
    }

    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.GetAllPlaces)]
    public async Task<Result<List<PlaceDto>>> GetAllPlaces(int pageNumber = 1, int pageSize = 10)
    {
        return await placeService.GetAllPlaces(pageNumber, pageSize);
    }
    
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.GetRecommendedPlaces)]
    public async Task<Result<List<PlaceDto>>> GetRecommendedPlaces(string? categoryName, int pageNumber = 1, int pageSize = 10,
        PlaceOrderBy orderBy = PlaceOrderBy.HighestRating)
    {
        return await placeService.GetRecommendedPlaces(categoryName, pageNumber, pageSize);
    }
    
    
    [TranslateResultToActionResult]
    [HttpPost(Routing.CustomerPlaces.GetCategoryPlaces)]
    public async Task<Result<List<PlaceDto>>> GetCategoryPlaces(CategoriesPageRequest model)
    {
        return await placeService.GetCategoryPlaces(model);
    }

    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.GetCategoryPlacesById)]
    public async Task<Result<List<PlaceDto>>> GetCategoryPlacesById(int categoryId, int? subCategoryId, SortingOptions? sortingOptions, int pageNumber =  1, int pageSize = 10)
    {
        return await placeService.GetCategoryPlacesById(categoryId, subCategoryId, sortingOptions, pageNumber, pageSize);
    }

    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.GetSubCategoryPlacesById)]
    public async Task<Result<List<PlaceDto>>> GetSubCategoryPlacesById(int subCategoryId,
        SortingOptions? sortingOptions, int pageNumber = 1, int pageSize = 10)
    {
        return await placeService.GetSubCategoryPlacesById(subCategoryId, sortingOptions, pageNumber, pageSize);
    }
    
    
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.RatesAndCount)]
    public async Task<Result<PlaceRatesDto>> RatesAndCount(int placeId,PlaceFilter? filter, int pageNumber = 1, int pageSize = 10)
    {
        return await placeService.RatesAndCount(placeId, filter, pageNumber, pageSize);
    }
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.RatesAndReactions)]
    public async Task<Result<List<UserRate>>> RatesAndReactions(int placeId, int pageNumber = 1, int pageSize= 10)
    {
        return await placeService.RatesAndReactions(placeId, pageNumber, pageSize);
    }
}
