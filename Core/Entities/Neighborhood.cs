namespace Domain_Layer.Entities;

public record Neighborhood
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    
    public int DistrictId { get; set; }
    public District District { get; set; } = null!;
}