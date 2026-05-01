using Application_Layer.Services.InteractionsAndFeedback;

namespace WebAPI.Controllers.Customer;

[ApiController]
public class FavouritesController(IFavouriteService favouriteService) : MyBaseController
{
    [HttpGet(Routing.CustomerFavourites.GetAll)]
    public async Task<IActionResult> GetFavourites(int pageNumber = 1, int pageSize = 10)
    {
        var result = await favouriteService.GetFavourites(pageNumber,pageSize);
        return HandleResult(result);
    }
    [HttpPost(Routing.CustomerFavourites.Add)]
    public async Task<IActionResult> AddToFavourite(int placeId)
    {
        var result = await favouriteService.AddToFavourite(placeId);
        return HandleResult(result);

    }
    [HttpDelete(Routing.CustomerFavourites.Remove)]
    public async Task<IActionResult> RemoveFromFavourite(int placeId)
    {
        var result = await favouriteService.RemoveFromFavourite(placeId);
        return HandleResult(result);
    }
}
