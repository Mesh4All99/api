namespace Application_Layer.Models.RequestDTO.ReviewController;

public record ReviewResponse
{
    public int ReviewId { get; set; }
    public int PlaceId { get; set; }
    public string PlaceName { get; set; } = null!;
    public sbyte RateValue { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}
