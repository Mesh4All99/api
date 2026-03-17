namespace Domain_Layer.Entities;

public record Location
{
    public int Id { get; set; }
    
    public string NearestLandmark { get; set; } = null!;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    
    public int DistrictId { get; set; }
    public int NeighborhoodId { get; set; }
    public int PlaceId { get; set; }


    public District District { get; set; } = null!;
    public Neighborhood Neighborhood { get; set; } = null!;
    public Place Place { get; set; } = null!;
}