using System.ComponentModel.DataAnnotations;
using Domain_Layer.Enums;

namespace Application_Layer.Models.SendDTO.PlaceController;

public record PlaceDto
{
    public string Name { get; set; } = null!;
    public string PlaceType { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Rate { get; set; } = null!;
    public string NoRates { get; set; } = null!;
}