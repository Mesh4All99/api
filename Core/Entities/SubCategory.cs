namespace Domain_Layer.Entities;

public record SubCategory
{
    public int SubCategoryId { get; set; }
    public string Name { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public ICollection<PlaceDetails> PlaceDetails { get; } = new List<PlaceDetails>();
}