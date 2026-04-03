using Domain_Layer.Enums;

namespace Domain_Layer.Entities;

public class Place
{
    public int PlaceId { get; set; }
    public string PlaceName { get; set; } = null!;
    public string? Description { get; set; }
    public string? Email { get; set; }
    public PlaceStatus State { get; set; } =  PlaceStatus.Active;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public TimeOnly? OpeningTime { get; set; }
    public TimeOnly? ClosingTime { get; set; }
    public List<WeekDays> UnavailableAt { get; set; } = [WeekDays.الجمعة];
    

    //Request Relationship 1:1
    public int RequestId { get; set; }
    public Request Request { get; set; } = null!;
    // Rates Relationship 1:M
    public ICollection<Review> Rates { get; } = new List<Review>();
    // Favourites Relationship 1:M
    public List<Favourite> FavouritedBy { get; set; } = new List<Favourite>();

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

// User Relationship M:?1
    public string UserId { get; set; } = null!;
    public User User { get; set; } = null!;
    
    // Location relationship
    public Location Location { get; set; } = null!;
    
    
    
    // commented 
    
    /*
     public string StreetName { get; set; }
    public string NearestLandmark { get; set; }
    public string Address {get;set;}
    public string WorkingHours {get;set;}
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Type { get; set; } = null!;
    public City City { get; set; }
    
    // place has only relation with subcategory not a category
       //public int CategoryId { get; set; }
       //public Category Category { get; set; } = null!;
    */

}