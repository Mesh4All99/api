namespace Domain_Layer.Entities;

public class PhoneNumber
{
    public string Number { get; set; } = null!;
    public int PlaceDetailsId { get; set; }
    public PlaceDetails? PlaceDetails { get; set; }
}