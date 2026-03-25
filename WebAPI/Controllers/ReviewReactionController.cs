using Application_Layer.Models.SendDTO.ReviewReactionController;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ReviewReactionController(IReviewReaction reviewReactionService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpPost("EngageToReview/{reviewId}")]
    public Task<Result<ReviewReactionDto>> EngageToReview(int reviewId, ReactionType reactionType)
    {
        return reviewReactionService.EngageToReview(reviewId, reactionType);
    }
    
    [TranslateResultToActionResult]
    [HttpPost("EngagementType/{reviewId}")]
    public Task<Result<ReactionType>> EngagementType(int reviewId)
    {
        return reviewReactionService.EngagementType(reviewId);
    }
}