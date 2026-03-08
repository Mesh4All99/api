using Application_Layer.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class FavouritesController(IFavouriteService favouriteService) : ControllerBase
{
    [HttpGet("GetFavourites")]
    public async Task<IActionResult> GetFavourites(int pageNumber = 1, int pageSize = 10)
    {
        var result = await favouriteService.GetFavourites(pageNumber,pageSize);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result);
    }

    [HttpPost("{placeid}")]
    public async Task<IActionResult> AddToFavourite(int placeId)
    {
        var result = await favouriteService.AddToFavourite(placeId);
        if(!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }

    [HttpDelete("{placeid}")]
    public async Task<IActionResult> RemoveFromFavourite(int placeId)
    {
        var result = await favouriteService.RemoveFromFavourite(placeId);
        if(!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }
}