using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.ReviewReactionController
{
    public class EngageToReviewDto
    {
        [Required(ErrorMessage = "نوع التفاعل مطلوب")]
        public ReactionType ReactionType { get; set; }
    }
}
