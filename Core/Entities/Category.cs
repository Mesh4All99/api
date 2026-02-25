using Domain_Layer.Enums;

namespace Domain_Layer.Entities;

public record Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;
    // Relationships
    public ICollection<SubCategory> SubCategories { get; } = new List<SubCategory>();
    public ICollection<PlaceDetails> PlaceDetails { get; } = new List<PlaceDetails>();
};