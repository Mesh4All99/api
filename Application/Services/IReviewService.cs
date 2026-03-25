using Application_Layer.Models.ReciveDTOs.RateController;
using Application_Layer.Models.ReciveDTOs.ReviewController;
using Application_Layer.Models.SendDTO.ReviewController;
using Ardalis.Result;

namespace Application_Layer.Services;

public interface IReviewService
{
    Task<Result<List<ReviewResponse>>> GetUserReviews(string userId, int pageNumber = 1, int pageSize = 10);
    Task<Result<List<ReviewResponse>>> GetMyRates(int? placeId, int pageNumber = 1, int pageSize = 10);
    Task<Result<ReviewResponse>> GetRate(string rateId);
    Task<Result<ReviewResponse>> AddRate(ReviewRequest model);
    Task<Result<ReviewEditRequest>> EditRate(int rateId, ReviewEditRequest model);
    Task<Result> DeleteRate(int rateId);
}