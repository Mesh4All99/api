namespace Domain_Layer.Entities;

public record Favourite
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    // Relationships
    public string IdentityUserId { get; set; } = null!;
    public int PlaceId { get; set; }
    // Navigations
    public User User { get; set; } = null!;
    public Place Place { get; set; } = null!;
}