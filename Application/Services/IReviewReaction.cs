using Application_Layer.Models.SendDTO.ReviewReactionController;
using Ardalis.Result;
using Domain_Layer.Enums;

namespace Application_Layer.Services;

public interface IReviewReaction
{
    Task<Result<ReviewReactionDto>> EngageToReview(int reviewId, ReactionType reactionType);
    Task<Result<ReactionType>> EngagementType(int reviewId);
}