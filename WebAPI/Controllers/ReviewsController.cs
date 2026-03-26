using Application_Layer.Extentions;
using Application_Layer.Models.ReciveDTOs.ReviewController;
using Application_Layer.Models.ReciveDTOs.ReviewReactionController;
using Application_Layer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ReviewsController(IReviewService reviewService) : ControllerBase
{
    [HttpGet("GetUserReviews")]
    public async Task<IActionResult> GetAllRates(string userId, int pageNumber = 1, int pageSize = 10)
    {
        var result = await reviewService.GetUserReviews(userId,pageNumber,pageSize);
        return result.ToActionResultController(this);
        
    }
    
    
    [Authorize(Roles = "User")]
    [HttpGet("GetMyRates")]
    public async Task<IActionResult> GetMyRates(int? placeId,int pageNumber = 1, int pageSize = 10)
    {
        var result = await reviewService.GetMyRates(placeId,pageNumber,pageSize);
        return result.ToActionResultController(this);
    }
    
    
    [HttpGet("GetRate/{rateId}")]
    public async Task<IActionResult> GetRate(string rateId)
    {
        var result = await reviewService.GetRate(rateId);
        return result.ToActionResultController(this);
    }
    
    
    [Authorize(Roles = "User")]
    [HttpPost("AddRate")]
    public async Task<IActionResult> AddRate([FromBody]ReviewRequest model)
    {
        var result = await reviewService.AddRate(model);
        return result.ToActionResultController(this);
    }
    
    
    [Authorize(Roles = "User,Admin")]
    [HttpPatch("UpdateRate/{rateId}")]
    public async Task<IActionResult> EditRate(int rateId, ReviewEditRequest model)
    {
        var result = await reviewService.EditRate(rateId, model);
        return result.ToActionResultController(this);
    }
    
    
    [Authorize(Roles = "User,Admin")]
    [HttpDelete("DeleteRate/{rateId}")]
    public async Task<IActionResult> DeleteRate(int rateId)
    {
        var result = await reviewService.DeleteRate(rateId);
        return result.ToActionResultController(this);
    }
    
    
    [Authorize(Roles = "User")]
    [HttpPost("{reviewId}/reaction")]
    public async Task<IActionResult> EngageToReview(int reviewId, EngageToReviewDto model)
    {
        var result = await reviewService.EngageToReview(reviewId, model);
        return result.ToActionResultController(this);
    }

    [Authorize(Roles = "User")]
    [HttpGet("{reviewId}/type")]
    public async Task<IActionResult> EngagementType(int reviewId)
    {
        var result = await reviewService.EngagementType(reviewId);
        return result.ToActionResultController(this);
    }
}