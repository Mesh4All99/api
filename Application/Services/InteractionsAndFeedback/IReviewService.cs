
namespace Application_Layer.Services.InteractionsAndFeedback;

public interface IReviewService
{
    Task<Result<List<ReviewResponse>>> GetUserReviews(string userId, int pageNumber = 1, int pageSize = 10);
    Task<Result<List<ReviewResponse>>> GetMyReviews(int? placeId, int pageNumber = 1, int pageSize = 10);
    Task<Result<ReviewResponse>> GetReview(string rateId);
    Task<Result<ReviewResponse>> AddReview(ReviewRequest model);
    Task<Result<ReviewEditRequest>> EditReview(int rateId, ReviewEditRequest model);
    Task<Result> DeleteReview(int rateId);
    Task<Result<ReviewReactionDto>> EngageToReview(int reviewId, EngageToReviewDto model);
    Task<Result<ReactionType>> EngagementType(int reviewId);
}
