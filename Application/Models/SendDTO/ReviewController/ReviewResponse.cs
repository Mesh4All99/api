namespace Application_Layer.Models.SendDTO.ReviewController;

public record ReviewResponse
{
    public int ReviewId { get; set; }
    public int PlaceId { get; set; }
    public string PlaceName { get; set; } = null!;
    public sbyte RateValue { get; set; }
    public string? Note { get; set; }
    public string CreatedAt { get; set; } = null!;
}
