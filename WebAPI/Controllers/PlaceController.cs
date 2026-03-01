using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Services;
using Application_Layer.Services.Impl;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class PlaceController : ControllerBase
{
    private readonly IPlaceService _placeService;

    public PlaceController(IPlaceService placeService)
    {
        _placeService = placeService;
    }

    [HttpGet("{placeName:alpha}")]
    public async Task<IActionResult> GetPlace(string placeName)
    {
        return Ok(await _placeService.SearchPlace(placeName));
    }
    [HttpGet("{placeId:int}")]
    public async Task<IActionResult> PlaceDetail(int placeId)
    {
        if (placeId == 0)
        {
            return BadRequest("لا يمكن ان يكون حقل الـ ID بصفر.");
        }
        if (await _placeService.GetPlaceBasicInfo(placeId) == null)
            return NotFound("لم يتم إجاد تفاصيل المحل المطلوب.");
        return Ok(await _placeService.GetPlaceBasicInfo(placeId));
    }

    [HttpGet("/recommendations")]
    public async Task<IActionResult> RecommendedPlaces(int pageNumber, int pageSize, string? categoryName)
    {
        return Ok(await _placeService.RecommendedPlacesAsync(pageNumber, pageSize,categoryName));
    }

    [HttpGet("HighestRating")]
    public async Task<IActionResult> HighestRatingPlaces(int pageNumber, int pageSize)
    {
        return Ok(await _placeService.HighestRatingPlacesAsync(pageNumber, pageSize));
    }
    [HttpGet("NewestRating")]
    public async Task<IActionResult> NewestRatingPlace(int pageNumber, int pageSize)
    {
        return Ok(await _placeService.NewestPlacesAsync(pageNumber, pageSize));
    }
    [HttpPost("GetCategoryPlaces")]
    public async Task<IActionResult> GetCategoryPlaces(CategoriesPageRequest model)
    {
        return Ok(await _placeService.GetCategoryPlacesWithFilter(model));
    }

    [HttpGet("BasicPlaceInfo/{PlaceId:int}")]
    public async Task<IActionResult> GetBasicPlaceInfo(int placeId)
    {
        return await _placeService.GetPlaceBasicInfo(placeId) == null
            ? Ok(await _placeService.GetPlaceBasicInfo(placeId))
            : BadRequest();
    }

    [HttpGet("RatesAndCount")]
    public async Task<IActionResult> RatesAndCount(int placeId,CommentFilter? filter, int page, int pageSize)
    {
        if (filter == null)
        {
            return BadRequest("filter is null");
        }
        return Ok(await _placeService.RatesAndCountTab(placeId, filter, page, pageSize));
    }
}