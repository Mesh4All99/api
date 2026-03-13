using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Services;
using Application_Layer.Services.Impl;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Customer;

[ApiController]
[Route("[controller]")]
public class PlaceController : ControllerBase
{
    private readonly IPlaceService _placeService;

    public PlaceController(IPlaceService placeService)
    {
        _placeService = placeService;
    }

    [HttpGet("Search/{placeName}")]
    public async Task<IActionResult> SearchPlaces(string placeName)
    {
        var result =await _placeService.SearchPlaces(placeName);
        if (!result.Succeeded) return BadRequest(result.Result);
        return Ok(result);
    }
    [HttpGet("Get/{placeId:int}")]
    public async Task<IActionResult> GetPlaceBasicInfo(int placeId)
    {
        if (placeId == 0)
        {
            return BadRequest("لا يمكن ان يكون حقل الـ ID بصفر.");
        }

        var result = await _placeService.GetPlaceBasicInfo(placeId);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        return Ok(result);
    }

    [HttpGet("recommendations")]
    public async Task<IActionResult> RecommendedPlaces(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        var result = await _placeService.RecommendedPlacesAsync(categoryName, pageNumber, pageSize);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        return Ok(result);
    }

    [HttpGet("HighestRating")]
    public async Task<IActionResult> HighestRatingPlaces(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        var result = await _placeService.HighestRatingPlacesAsync(categoryName, pageNumber, pageSize);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        return Ok(result);
    }
    [HttpGet("NewestRating")]
    public async Task<IActionResult> NewestRatingPlace(string? categoryName,int pageNumber = 1, int pageSize = 10)
    {
        var result = await _placeService.NewestPlacesAsync(categoryName, pageNumber, pageSize);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        return Ok(result);
    }
    [HttpPost("GetCategoryPlaces")]
    public async Task<IActionResult> GetCategoryPlaces(CategoriesPageRequest model)
    {
        var result = await _placeService.GetCategoryPlacesWithFilter(model);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        return Ok(result);
    }

    [HttpGet("BasicPlaceInfo/{PlaceId:int}")]
    public async Task<IActionResult> GetBasicPlaceInfo(int placeId)
    {
        var result = await _placeService.GetPlaceBasicInfo(placeId);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        return Ok(result);
    }

    [HttpGet("RatesAndCount")]
    public async Task<IActionResult> RatesAndCount(int placeId,CommentFilter? filter, int page, int pageSize)
    {
        var result = await _placeService.RatesAndCountTab(placeId, filter, page, pageSize);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        return Ok(result);
    }
}