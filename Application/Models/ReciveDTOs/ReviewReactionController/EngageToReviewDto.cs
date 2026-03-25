using System.ComponentModel.DataAnnotations;
using Domain_Layer.Enums;

namespace Application_Layer.Models.ReciveDTOs.ReviewReactionController;

public record EngageToReviewDto
{
    [Required]
    public ReactionType ReactionType { get; set; }
}