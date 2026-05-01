
using Application_Layer.Services.PlacesManagement;

namespace WebAPI.Controllers.Customer;

[ApiController]
public class PlaceController(IPlaceService placeService) : MyBaseController
{
    [HttpGet(Routing.CustomerPlaces.Search)]
    public async Task<IActionResult> SearchPlaces(string placeName)
    {
        var result = await placeService.SearchPlaces(placeName);
        return HandleResult(result);
    }
    
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.GetById)]
    public async Task<IActionResult> SearchPlaceById(int placeId)
    {
        var result = await placeService.SearchPlaceById(placeId);
        return HandleResult(result);
    }
    
    [HttpGet(Routing.CustomerPlaces.GetAll)]
    public async Task<IActionResult> GetPlacesAsync(
        [FromQuery]string? categoryName,
        [FromQuery]int pageNumber = 1, 
        [FromQuery]int pageSize = 10,
        [FromQuery]PlaceOrderBy orderBy = PlaceOrderBy.HighestRating)
    {
        var result = await placeService.GetPlacesAsync(categoryName, pageNumber, pageSize);
        return HandleResult(result);
    }
    
    [HttpPost(Routing.CustomerPlaces.GetByCategory)]
    public async Task<IActionResult> GetCategoryPlaces(CategoriesPageRequest model)
    {
        var result = await placeService.GetCategoryPlaces(model);
        return HandleResult(result);
    }
    
    [HttpGet(Routing.CustomerPlaces.RatesAndCount)]
    public async Task<IActionResult> RatesAndCount(int placeId,PlaceFilter? filter, int pageNumber = 1, int pageSize = 10)
    {
        var result = await placeService.RatesAndCountTab(placeId, filter, pageNumber, pageSize);
        return HandleResult(result);
        
    }
    [HttpGet(Routing.CustomerPlaces.RatesAndReactions)]
    public async Task<IActionResult> RatesAndReactions(int placeId, int pageNumber = 1, int pageSize= 10)
    {
        var result = await placeService.RatesAndReactions(placeId, pageNumber, pageSize);
        return HandleResult(result);
    }
}
