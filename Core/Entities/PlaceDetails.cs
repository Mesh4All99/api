using Domain_Layer.Enums;

namespace Domain_Layer.Entities;

public record PlaceDetails
{
  public int PlaceDetailsId { get; set; }
  public string PlaceName { get; set; } = null!;
  public string? Description { get; set; }
  public string? WorkingHours { get; set; }
  public string Type { get; set; } = null!;
  public City City { get; set; }
  public string? Address { get; set; }
  public string? Email { get; set; }
  // Request Relationship 1:1
  public int RequestId { get; set; }
  public Request Request { get; set; } = null!;
  // Place Relationship ?1:1
  public Place? Place { get; set; }
  // CommericalRegisteration Relationship
  public int CommericalRegisterationId { get; set; }
  public CommericalRegisteration CommericalRegisteration { get; set; } = null!;
  // PhoneNumber Relationship
  public ICollection<PhoneNumber> Phones { get; set; } = new List<PhoneNumber>();

  // Images Relationship ?1:M 
  public ICollection<PlaceImage>? Images { get; set; }
  // Sub-Categories RelationShip ?M:1
  public int SubCategoryId { get; set; }
  public SubCategory SubCategory { get; set; } = null!;
};