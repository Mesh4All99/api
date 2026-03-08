using Application_Layer.Models;
using Application_Layer.Models.SendDTO.FavouriteController;

namespace Application_Layer.Services;

public interface IFavouriteService
{
    Task<ApiResult<List<UserFavourites>>> GetFavourites(int pageNumber, int pageSize);
    Task<ApiResult<string>> AddToFavourite(int placeId);
    Task<ApiResult<string>> RemoveFromFavourite(int placeId);
}