using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.ReviewController;

public record ReviewRequest
{
    [Required(ErrorMessage = "الرجاء إدخال اي دي المحل.")]
    public int PlaceId { get; set; }
    [Range(1,5, ErrorMessage = "التقيم لايمكن ان يكون اقل من 1 و اكثر من 5.")]
    [Required(ErrorMessage = "لايمكن ان يكون التقيم فارغاً.")]
    public sbyte RateValue { get; set; }
    public string? Note { get; set; }
}