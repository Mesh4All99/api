using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Mvc;
using Application_Layer.Helper;

namespace WebAPI.Controllers.Customer;

[ApiController]
public class PlaceController(IPlaceService placeService) : ControllerBase
{
    [HttpGet(Routing.CustomerPlaces.Search)]
    [TranslateResultToActionResult]
    public async Task<Result<List<PlaceDto>>> SearchPlaces(string placeName)
    {
        return await placeService.SearchPlaces(placeName);
    }
    
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.GetById)]
    public async Task<Result<PlaceDto>> SearchPlaceById(int placeId)
    {
        return await placeService.SearchPlaceById(placeId);
    }
    
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.GetAll)]
    public async Task<Result<List<PlaceDto>>> GetPlacesAsync(
        [FromQuery]string? categoryName,
        [FromQuery]int pageNumber = 1, 
        [FromQuery]int pageSize = 10,
        [FromQuery]PlaceOrderBy orderBy = PlaceOrderBy.HighestRating)
    {
        return await placeService.GetPlacesAsync(categoryName, pageNumber, pageSize);
    }
    
    [TranslateResultToActionResult]
    [HttpPost(Routing.CustomerPlaces.GetByCategory)]
    public async Task<Result<List<PlaceDto>>> GetCategoryPlaces(CategoriesPageRequest model)
    {
        return await placeService.GetCategoryPlaces(model);
    }
    
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.RatesAndCount)]
    public async Task<Result<PlaceRatesDto>> RatesAndCount(int placeId,PlaceFilter? filter, int pageNumber = 1, int pageSize = 10)
    {
        return await placeService.RatesAndCountTab(placeId, filter, pageNumber, pageSize);
        
    }
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerPlaces.RatesAndReactions)]
    public async Task<Result<List<UserRate>>> RatesAndReactions(int placeId, int pageNumber = 1, int pageSize= 10)
    {
        return await placeService.RatesAndReactions(placeId, pageNumber, pageSize);
    }
}