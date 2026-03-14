using Domain_Layer.Enums;

namespace Domain_Layer.Entities;

public record Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;
    public string? CategoryIcon { get; set; } = string.Empty;

    // Relationships
    public ICollection<SubCategory> SubCategories { get; } = new List<SubCategory>();
    public ICollection<Place> Place { get; } = new List<Place>();
};