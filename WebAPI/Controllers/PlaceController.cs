using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Services;
using Application_Layer.Services.Impl;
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

    [HttpGet("{placeName}")]
    public async Task<IActionResult> GetPlace(string placeName)
    {
        return Ok(await _placeService.GetPlacesAsync(placeName));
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
    [HttpPost("GetPlace")]
    public async Task<IActionResult> GetPlace(CategoriesPageRequest model)
    {
        return Ok(await _placeService.GetPlacesAsync(model));
    }
}