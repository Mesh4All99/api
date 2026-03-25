using Application_Layer.Models.ReciveDTOs.ReviewReactionController;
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
    [HttpPost("{reviewId}/reaction")]
    public Task<Result<ReviewReactionDto>> EngageToReview(int reviewId, [FromBody] EngageToReviewDto model)
    {
        return reviewReactionService.EngageToReview(reviewId, model);
    }
    
    [TranslateResultToActionResult]
    [HttpGet("EngagementType/{reviewId}")]
    public Task<Result<ReactionType>> EngagementType(int reviewId)
    {
        return reviewReactionService.EngagementType(reviewId);
    }
}