using Application_Layer.Models.SendDTO.FavouriteController;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Application_Layer.Helper;

namespace WebAPI.Controllers.Customer;

[ApiController]
public class FavouritesController(IFavouriteService favouriteService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpGet(Routing.CustomerFavourites.GetAll)]
    public async Task<Result<List<UserFavourites>>> GetFavourites(int pageNumber = 1, int pageSize = 10)
    {
        return await favouriteService.GetFavourites(pageNumber,pageSize);
    }
    [TranslateResultToActionResult]
    [HttpPost(Routing.CustomerFavourites.Add)]
    public async Task<Result> AddToFavourite(int placeId)
    {
        return await favouriteService.AddToFavourite(placeId);
        
    }
    [TranslateResultToActionResult]
    [HttpDelete(Routing.CustomerFavourites.Remove)]
    public async Task<Result<string>> RemoveFromFavourite(int placeId)
    {
        return await favouriteService.RemoveFromFavourite(placeId);
    }
}