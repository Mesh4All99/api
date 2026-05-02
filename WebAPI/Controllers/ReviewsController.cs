using System.ComponentModel.DataAnnotations;
using Application_Layer.Models.RequestDTO.ReviewController;
using Application_Layer.Services.InteractionsAndFeedback;

namespace WebAPI.Controllers;

[ApiController]
public class ReviewsController(IReviewService reviewService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpGet(Routing.Reviews.GetUserReviews)]
    public async Task<Result<List<ReviewResponse>>> GetAllReviews(
        [Required(ErrorMessage = "يجب إدخال المعرف الخاص بالمستخدم")]string userId,
        int pageNumber = 1,
        int pageSize = 10)
    {
        return await reviewService.GetUserReviews(userId, pageNumber,pageSize);
    }
    
    [TranslateResultToActionResult]
    [HttpGet(Routing.Reviews.GetMyReviews)]
    public async Task<Result<List<ReviewResponse>>> GetMyReviews(
        [Required(ErrorMessage = "يجب إدخال المعرف الخاص بالمحل")]int placeId,
        int pageNumber = 1,
        int pageSize = 10)
    {
        return await reviewService.GetMyReviews(placeId,pageNumber,pageSize);
    }
    
    [TranslateResultToActionResult]
    [HttpGet(Routing.Reviews.GetReview)]
    public async Task<Result<ReviewResponse>> GetReview([Required(ErrorMessage = "يجب إدخال المعرف الخاص بالتعليق")]string reviewId)
    {
        return await reviewService.GetReview(reviewId);
    }
    
    [TranslateResultToActionResult]
    [HttpPost(Routing.Reviews.AddReview)]
    public async Task<Result<ReviewResponse>> AddReview([Required(ErrorMessage = "يجب إدخال المعرف الخاص بالمحل")]int placeId,
        [FromBody]ReviewRequest model)
    {
        return await reviewService.AddReview(model);
    }
    
    [TranslateResultToActionResult]
    [HttpPatch(Routing.Reviews.EditReview)]
    public async Task<Result<ReviewEditRequest>> EditReview([Required(ErrorMessage = "يجب إدخال المعرف الخاص بالتعليق")]int reviewId, ReviewEditRequest model)
    {
        return await reviewService.EditReview(reviewId, model);
    }
    
    [TranslateResultToActionResult]
    [HttpDelete(Routing.Reviews.DeleteReview)]
    public async Task<Result> DeleteReview([Required(ErrorMessage = "يجب إدخال المعرف الخاص بالتعليق")]int reviewId)
    {
        return await reviewService.DeleteReview(reviewId);
    }
    
    [TranslateResultToActionResult]
    [HttpPost(Routing.Reviews.EngageToReview)]
    public async Task<Result<ReviewReactionDto>> EngageToReview([Required(ErrorMessage = "يجب إدخال المعرف الخاص بالتعليق")]int reviewId, EngageToReviewDto model)
    {
        return await  reviewService.EngageToReview(reviewId, model);
    }
    [TranslateResultToActionResult]
    [HttpGet(Routing.Reviews.EngagementType)]
    public async Task<Result<ReactionType>> EngagementType([Required(ErrorMessage = "يجب إدخال المعرف الخاص بالتعليق")]int reviewId)
    {
        return await reviewService.EngagementType(reviewId);
    }
}
