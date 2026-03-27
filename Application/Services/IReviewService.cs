using Application_Layer.Models.ReciveDTOs.RateController;
using Application_Layer.Models.ReciveDTOs.ReviewController;
using Application_Layer.Models.ReciveDTOs.ReviewReactionController;
using Application_Layer.Models.SendDTO.ReviewController;
using Application_Layer.Models.SendDTO.ReviewReactionController;
using Ardalis.Result;
using Domain_Layer.Enums;

namespace Application_Layer.Services;

public interface IReviewService
{
    Task<Result<List<ReviewResponse>>> GetUserReviews(string userId, int pageNumber = 1, int pageSize = 10);
    Task<Result<List<ReviewResponse>>> GetMyRates(int? placeId, int pageNumber = 1, int pageSize = 10);
    Task<Result<ReviewResponse>> GetRate(string rateId);
    Task<Result<ReviewResponse>> AddRate(ReviewRequest model);
    Task<Result<ReviewEditRequest>> EditRate(int rateId, ReviewEditRequest model);
    Task<Result> DeleteRate(int rateId);
    Task<Result<ReviewReactionDto>> EngageToReview(int reviewId, EngageToReviewDto model);
    Task<Result<ReactionType>> EngagementType(int reviewId);
}