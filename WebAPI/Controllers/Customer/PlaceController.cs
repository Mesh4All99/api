using Application_Layer.Extentions;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Services;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Customer;

[ApiController]
[Route("[controller]")]
public class PlaceController(IPlaceService placeService) : ControllerBase
{
    [HttpGet("Search/{placeName}")]
    public async Task<IActionResult> SearchPlaces(string placeName)
    {
        var result = await placeService.SearchPlaces(placeName);
        return result.ToActionResultController(this);
    }
    
    [HttpGet("Get/{placeId:int}")]
    public async Task<IActionResult> SearchPlaceById(int placeId)
    {
        var result = await placeService.SearchPlaceById(placeId);
        return result.ToActionResultController(this);
    }
    
    [HttpGet("recommendations")]
    public async Task<IActionResult> RecommendedPlaces(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        var result = await placeService.RecommendedPlacesAsync(categoryName, pageNumber, pageSize);
        return result.ToActionResultController(this);
    }
    
    [HttpGet("HighestRating")]
    public async Task<IActionResult> HighestRatingPlaces(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        var result = await placeService.HighestRatingPlacesAsync(categoryName, pageNumber, pageSize);
        return result.ToActionResultController(this);
    }
    
    [HttpGet("NewestRating")]
    public async Task<IActionResult> NewestRatingPlace(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        var result = await placeService.NewestPlacesAsync(categoryName, pageNumber, pageSize);
        return result.ToActionResultController(this);
    }
    
    [HttpPost("GetCategoryPlaces")]
    public async Task<IActionResult> GetCategoryPlaces(CategoriesPageRequest model)
    {
        var result = await placeService.GetCategoryPlaces(model);
        return result.ToActionResultController(this);
    }
    
    [HttpGet("RatesAndCount")]
    public async Task<IActionResult> RatesAndCount(int placeId,PlaceFilter? filter, int pageNumber = 1, int pageSize = 10)
    {
        var result = await placeService.RatesAndCountTab(placeId, filter, pageNumber, pageSize);
        return result.ToActionResultController(this);
        
    }
    
    [HttpGet("RatesAndReactions")]
    public async Task<IActionResult> RatesAndReactions(int placeId, int pageNumber = 1, int pageSize= 10)
    {
        var result = await placeService.RatesAndReactions(placeId, pageNumber, pageSize);
        return result.ToActionResultController(this);
    }
}