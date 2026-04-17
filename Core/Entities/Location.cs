namespace Domain_Layer.Entities;

public class Location
{
    public int Id { get; set; }
    //ÇŞÑÈ ãÚáã
    public string NearestLandmark { get; set; } = null!;
    // ÎØ ÇáÚÑÖ
    public double Latitude { get; set; }
    // ÎØ Øæá

    public double Longitude { get; set; }
    
    public int DirectorateId { get; set; }
    public int DistrictId { get; set; }
    public int PlaceId { get; set; }


    public Directorate Directorate { get; set; } = null!;
    public District District { get; set; } = null!;
}
