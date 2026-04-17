
namespace Application_Layer.Services;

public interface IFavouriteService
{
    Task<Result<List<UserFavourites>>> GetFavourites(int pageNumber, int pageSize);
    Task<Result> AddToFavourite(int placeId);
    Task<Result<string>> RemoveFromFavourite(int placeId);
}
