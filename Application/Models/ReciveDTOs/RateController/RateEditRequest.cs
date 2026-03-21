namespace Application_Layer.Models.ReciveDTOs.RateController;

public sealed record RateEditRequest
{
    public sbyte RateValue { get; set; }
    public string? Note { get; set; }
}