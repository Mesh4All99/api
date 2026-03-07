using Domain_Layer.Enums;

namespace Domain_Layer.Entities;

public record Place
{
    public int PlaceId { get; set; }
    public string PlaceName { get; set; } = null!;
    public string? Description { get; set; }
    public string? WorkingHours { get; set; }
    public City City { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public PlaceStatus State { get; set; } =  PlaceStatus.Active;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    //Request Relationship 1:1
    public int RequestId { get; set; }
    public Request Request { get; set; } = null!;
    // Rates Relationship 1:M
    public ICollection<Rate> Rates { get; } = new List<Rate>();
    // Favourites Relationship 1:M
    public ICollection<Favourite> FavouritedBy { get; set; } =  new List<Favourite>();
    // User Relationship M:?1
    public string UserId { get; set; } = null!;
    public User User { get; set; } = null!;
    // CommericalRegisteration Relationship
    public int CommericalRegisterationId { get; set; }
    public CommericalRegisteration CommericalRegisteration { get; set; } = null!;
    // PhoneNumber Relationship
    public ICollection<PhoneNumber> Phones { get; set; } = new List<PhoneNumber>();
    // Images Relationship ?1:M 
    public ICollection<PlaceImage> Images { get; set; } = new List<PlaceImage>();
    // Sub-Categories RelationShip ?M:1
    public int SubCategoryId { get; set; }
    public SubCategory SubCategory { get; set; } = null!;
}