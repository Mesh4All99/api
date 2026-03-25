using Application_Layer.Models.ReciveDTOs.ReviewReactionController;
using Application_Layer.Models.SendDTO.ReviewReactionController;
using Ardalis.Result;
using Domain_Layer.Enums;

namespace Application_Layer.Services;

public interface IReviewReaction
{
    Task<Result<ReviewReactionDto>> EngageToReview(int reviewId, EngageToReviewDto model);
    Task<Result<ReactionType>> EngagementType(int reviewId);
}