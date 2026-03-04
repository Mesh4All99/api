using Domain_Layer.Enums;

namespace Domain_Layer.Entities;

public record Request
{
    public int RequestId { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public RequestStates State { get; set; }
    public string? RejectionReason { get; set; }
    // PlaceDetails Relationship 1:1
    public PlaceDetails PlaceDetails { get; set; } = null!;
    public Place? Place { get; set; }
    // User Relationship M:1
    public string UserId { get; set; } = null!;
    public User User { get; set; } = null!;
}