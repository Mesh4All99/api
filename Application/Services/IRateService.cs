using Application_Layer.Models.ReciveDTOs.RateController;
using Application_Layer.Models.SendDTO.RateController;
using Ardalis.Result;

namespace Application_Layer.Services;

public interface IRateService
{
    Task<Result<List<RateResponse>>> GetUserRates(string userId, int pageNumber = 1, int pageSize = 10);
    Task<Result<List<RateResponse>>> GetMyRates(int? placeId, int pageNumber = 1, int pageSize = 10);
    Task<Result<RateResponse>> GetRate(string rateId);
    Task<Result<RateResponse>> AddRate(RateRequest model);
    Task<Result<RateEditRequest>> EditRate(int rateId, RateEditRequest model);
    Task<Result> DeleteRate(int rateId);
}