using Application_Layer.Services.InteractionsAndFeedback;

namespace WebAPI.Controllers;

[ApiController]
public class ReviewsController(IReviewService reviewService) : MyBaseController
{
    [HttpGet(Routing.Reviews.GetUserReviews)]
    public async Task<IActionResult> GetAllReviews(string userId, int pageNumber = 1, int pageSize = 10)
    {
        var result = await reviewService.GetUserReviews(userId,pageNumber,pageSize);
        return HandleResult(result);

    }
    
    
    [HttpGet(Routing.Reviews.GetMyReviews)]
    public async Task<IActionResult> GetMyReviews(int? placeId,int pageNumber = 1, int pageSize = 10)
    {
        var result = await reviewService.GetMyReviews(placeId,pageNumber,pageSize);
        return HandleResult(result);
        
    }
    
    
    [HttpGet(Routing.Reviews.GetReview)]
    public async Task<IActionResult> GetReview(string reviewId)
    {
        var result = await reviewService.GetReview(reviewId);
        return HandleResult(result);
    }
    
    
    [HttpPost(Routing.Reviews.AddReview)]
    public async Task<IActionResult> AddReview(int placeId,[FromBody]ReviewRequest model)
    {
        var result = await reviewService.AddReview(placeId,model);
        return HandleResult(result);
    }
    
    
    [HttpPatch(Routing.Reviews.EditReview)]
    public async Task<IActionResult> EditReview(int reviewId, ReviewEditRequest model)
    {
        var result = await reviewService.EditReview(reviewId, model);
        return HandleResult(result);
    }
    
    
    [HttpDelete(Routing.Reviews.DeleteReview)]
    public async Task<IActionResult> DeleteReview(int reviewId)
    {
        var result = await reviewService.DeleteReview(reviewId);
        return HandleResult(result);
        
    }
    
    
    [HttpPost(Routing.Reviews.EngageToReview)]
    public async Task<IActionResult> EngageToReview(int reviewId, EngageToReviewDto model)
    {
        var result = await  reviewService.EngageToReview(reviewId, model);
        return HandleResult(result);
    }

    [HttpGet(Routing.Reviews.EngagementType)]
    public async Task<IActionResult> EngagementType(int reviewId)
    {
        var result = await reviewService.EngagementType(reviewId);
        return HandleResult(result);
    }
}
