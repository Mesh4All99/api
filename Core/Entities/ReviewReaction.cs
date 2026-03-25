using Domain_Layer.Enums;

namespace Domain_Layer.Entities;

public class ReviewReaction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public int ReviewId { get; set; }
    public string UserId { get; set; } = null!;
    public ReactionType Type { get; set; }
}