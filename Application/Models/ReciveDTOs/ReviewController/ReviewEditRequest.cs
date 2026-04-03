namespace Application_Layer.Models.ReciveDTOs.ReviewController;

public sealed record ReviewEditRequest
{
    public sbyte RateValue { get; set; }
    public string? Note { get; set; }
}