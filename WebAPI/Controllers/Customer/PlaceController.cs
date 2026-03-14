using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.PlaceController;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Customer;

[ApiController]
[Route("[controller]")]
public class PlaceController(IPlaceService placeService) : ControllerBase
{
    [HttpGet("Search/{placeName}")]
    [TranslateResultToActionResult]
    public async Task<Result<List<MainPage>>> SearchPlaces(string placeName)
    {
        return await placeService.SearchPlaces(placeName);
    }
    
    [TranslateResultToActionResult]
    [HttpGet("Get/{placeId:int}")]
    public async Task<Result<DetailsOfPlaceSectionDto>> GetPlaceBasicInfo(int placeId)
    {
        return await placeService.GetPlaceBasicInfo(placeId);
    }

    [TranslateResultToActionResult]
    [HttpGet("recommendations")]
    public async Task<Result<List<MainPage>>> RecommendedPlaces(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        return await placeService.RecommendedPlacesAsync(categoryName, pageNumber, pageSize);
    }

    [HttpGet("HighestRating")]
    [TranslateResultToActionResult]
    public async Task<Result<List<MainPage>>> HighestRatingPlaces(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        return await placeService.HighestRatingPlacesAsync(categoryName, pageNumber, pageSize);
    }
    [TranslateResultToActionResult]
    [HttpGet("NewestRating")]
    public async Task<Result<List<MainPage>>> NewestRatingPlace(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        return await placeService.NewestPlacesAsync(categoryName, pageNumber, pageSize);
    }
    [TranslateResultToActionResult]
    [HttpPost("GetCategoryPlaces")]
    public async Task<Result<List<CategoryPageDto>>> GetCategoryPlaces(CategoriesPageRequest model)
    {
        return await placeService.GetCategoryPlaces(model);
    }
    
    [TranslateResultToActionResult]
    [HttpGet("RatesAndCount")]
    public async Task<Result<PlaceRatesDto>> RatesAndCount(int placeId,CommentFilter? filter, int pageNumber = 1, int pageSize = 10)
    {
        return await placeService.RatesAndCountTab(placeId, filter, pageNumber, pageSize);
        
    }
}