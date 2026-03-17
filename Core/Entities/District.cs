namespace Domain_Layer.Entities;

public record District
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    
    public int DirectorateId { get; set; }
    public Directorate Directorate { get; set; } = null!;
}