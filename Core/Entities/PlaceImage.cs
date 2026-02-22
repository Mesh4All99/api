namespace Domain_Layer.Entities;

public record PlaceImage()
{
    public int PlaceImageId { get; init; }
    public string ImageUrl { get; set; } = null!;
    //PlaceDetails Relationship M: 1
    public int PlaceDetailsId { get; set; }
    public PlaceDetails PlaceDetails { get; set; } = null!;
}