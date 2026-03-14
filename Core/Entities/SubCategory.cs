namespace Domain_Layer.Entities;

public record SubCategory
{
    public int SubCategoryId { get; set; }
    public string Name { get; set; } = null!;
    //
    public ICollection<Place> Places { get; set; } = new List<Place>();
    //
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public ICollection<Place> Place{ get; } = new List<Place>();
}