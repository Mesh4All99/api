namespace Application_Layer.Models.SendDTO.RateController;

public record RateResponse
{
    public int RateId { get; set; }
    public int PlaceId { get; set; }
    public string PlaceName { get; set; } = null!;
    public sbyte RateValue { get; set; }
    public string? Note { get; set; }
    public string CreatedAt { get; set; } = null!;
}