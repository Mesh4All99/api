using System.ComponentModel.DataAnnotations;

namespace Domain_Layer.Entities;

public record Rate
{
    public int RateId { get; set; }
    [Range(1,5)]
    public sbyte RateValue { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Note { get; set; }
    //Place Relationship M:1
    public int PlaceId { get; set; }
    public Place Place { get; set; } = null!;
    // User Relationship
    public string UserId { get; set; } = null!;
    public User User { get; set; } = null!;
}   

