using Application_Layer.Models.SendDTO.FavouriteController;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Customer;

[ApiController]
[Route("[controller]")]
public class FavouritesController(IFavouriteService favouriteService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpGet("GetFavourites")]
    public async Task<Result<List<UserFavourites>>> GetFavourites(int pageNumber = 1, int pageSize = 10)
    {
        return await favouriteService.GetFavourites(pageNumber,pageSize);
    }
    [TranslateResultToActionResult]
    [HttpPost("{placeid}")]
    public async Task<Result> AddToFavourite(int placeId)
    {
        return await favouriteService.AddToFavourite(placeId);
        
    }
    [TranslateResultToActionResult]
    [HttpDelete("{placeid}")]
    public async Task<Result<string>> RemoveFromFavourite(int placeId)
    {
        return await favouriteService.RemoveFromFavourite(placeId);
    }
}