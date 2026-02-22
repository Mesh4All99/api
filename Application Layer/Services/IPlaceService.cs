using Domain_Layer.Entities;

namespace Application_Layer.Services;

public interface IPlaceService
{
    Task<List<Place>> GetPlacesAsync();
    Task<List<Place>> GetPlacesForUsersAsync();
}