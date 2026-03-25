using Domain_Layer.Enums;

namespace Application_Layer.Models.SendDTO.ReviewReactionController;

public record ReviewReactionDto
{
    public ReviewReactionStatus State { get; set; }
    public int ReviewId { get; set; }
    public int LikesCount { get; set; }
    public int DislikesCount { get; set; }
};