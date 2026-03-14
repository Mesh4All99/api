using Domain_Layer.Enums;

namespace Application_Layer.Models.SendDTO.FavouriteController;

public record UserFavourites
{
    public int PlaceId { get; set; }
    public string PlaceName { get; set; } = null!;
    public City City { get; set; }
    public string Location { get; set; } = null!;
    public DateTime FavouritedAt { get; set; }
}