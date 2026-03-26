using Application_Layer.Extentions;
using Application_Layer.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Customer;

[ApiController]
[Route("[controller]")]
public class FavouritesController(IFavouriteService favouriteService) : ControllerBase
{
    [HttpGet("GetFavourites")]
    public async Task<IActionResult> GetFavourites(int pageNumber = 1, int pageSize = 10)
    {
        var result = await favouriteService.GetFavourites(pageNumber,pageSize);
        return result.ToActionResultController(this);
    }
    [HttpPost("{placeid}")]
    public async Task<IActionResult> AddToFavourite(int placeId)
    {
        var result = await favouriteService.AddToFavourite(placeId);
        return result.ToActionResultController(this);
        
    }
    [HttpDelete("{placeid}")]
    public async Task<IActionResult> RemoveFromFavourite(int placeId)
    {
        var result = await favouriteService.RemoveFromFavourite(placeId);
        return result.ToActionResultController(this);
    }
}