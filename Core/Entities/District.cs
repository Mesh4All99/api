namespace Domain_Layer.Entities;

public record District
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}