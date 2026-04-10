using Application_Layer.Models.ReciveDTOs.ReviewController;
using Application_Layer.Models.ReciveDTOs.ReviewReactionController;
using Application_Layer.Models.SendDTO.ReviewController;
using Application_Layer.Models.SendDTO.ReviewReactionController;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ReviewsController(IReviewService reviewService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpGet("GetUserReviews")]
    public async Task<Result<List<ReviewResponse>>> GetAllReviews(string userId, int pageNumber = 1, int pageSize = 10)
    {
        return await reviewService.GetUserReviews(userId,pageNumber,pageSize);
        
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User")]
    [HttpGet("GetMyRates")]
    public async Task<Result<List<ReviewResponse>>> GetMyReviews(int? placeId,int pageNumber = 1, int pageSize = 10)
    {
        return await reviewService.GetMyReviews(placeId,pageNumber,pageSize);
        
    }
    
    
    [TranslateResultToActionResult]
    [HttpGet("GetRate/{reviewId}")]
    public async Task<Result<ReviewResponse>> GetReview(string reviewId)
    {
        return await reviewService.GetReview(reviewId);
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User")]
    [HttpPost("AddRate")]
    public async Task<Result<ReviewResponse>> AddReview([FromBody]ReviewRequest model)
    {
        await reviewService.AddReview(model);
        return Result.Success();
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User,Admin")]
    [HttpPatch("UpdateRate/{reviewId}")]
    public async Task<Result<ReviewEditRequest>> EditReview(int reviewId, ReviewEditRequest model)
    {
        return await reviewService.EditReview(reviewId, model);
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User,Admin")]
    [HttpDelete("DeleteRate/{reviewId}")]
    public async Task<Result> DeleteReview(int reviewId)
    {
        return await reviewService.DeleteReview(reviewId);
        
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User")]
    [HttpPost("{reviewId}/reaction")]
    public async Task<Result<ReviewReactionDto>> EngageToReview(int reviewId, EngageToReviewDto model)
    {
        return await  reviewService.EngageToReview(reviewId, model);
    }

    [TranslateResultToActionResult]
    [Authorize(Roles = "User")]
    [HttpGet("{reviewId}/type")]
    public async Task<Result<ReactionType>> EngagementType(int reviewId)
    {
        return await reviewService.EngagementType(reviewId);
    }
}