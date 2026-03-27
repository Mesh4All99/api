using Application_Layer.Models.ReciveDTOs.RateController;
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
    public async Task<Result<List<ReviewResponse>>> GetAllRates(string userId, int pageNumber = 1, int pageSize = 10)
    {
        return await reviewService.GetUserReviews(userId,pageNumber,pageSize);
        
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User")]
    [HttpGet("GetMyRates")]
    public async Task<Result<List<ReviewResponse>>> GetMyRates(int? placeId,int pageNumber = 1, int pageSize = 10)
    {
        return await reviewService.GetMyRates(placeId,pageNumber,pageSize);
        
    }
    
    
    [TranslateResultToActionResult]
    [HttpGet("GetRate/{rateId}")]
    public async Task<Result<ReviewResponse>> GetRate(string rateId)
    {
        return await reviewService.GetRate(rateId);
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User")]
    [HttpPost("AddRate")]
    public async Task<Result<ReviewResponse>> AddRate([FromBody]ReviewRequest model)
    {
        await reviewService.AddRate(model);
        return Result.Success();
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User,Admin")]
    [HttpPatch("UpdateRate/{rateId}")]
    public async Task<Result<ReviewEditRequest>> EditRate(int rateId, ReviewEditRequest model)
    {
        return await reviewService.EditRate(rateId, model);
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User,Admin")]
    [HttpDelete("DeleteRate/{rateId}")]
    public async Task<Result> DeleteRate(int rateId)
    {
        return await reviewService.DeleteRate(rateId);
        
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