using Domain_Layer.Enums;

namespace Domain_Layer.Entities;

public record Place
{
    public int PlaceId { get; set; }
    public PlaceStatus State { get; set; } =  PlaceStatus.Active;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    //Request Relationship 1:1
    public int? RequestId { get; set; }
    public Request Request { get; set; } = null!;
    // Rates Relationship 1:M
    public ICollection<Rate> Rates { get; } = new List<Rate> { };
    // Favourites Relationship 1:M
    public List<Favourite> FavouritedBy { get; set; } = new();
    // PlaceDetails Relationship 1:?1
    public int PlaceDetailsId { get; set; }
    public PlaceDetails? PlaceDetails { get; set; }
    // User Relationship M:?1
    public string UserId { get; set; } = null!;
    public User User { get; set; } = null!;
}