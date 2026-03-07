using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.RateController;
using Application_Layer.Models.SendDTO.RateController;

namespace Application_Layer.Services;

public interface IRateService
{
    Task<ApiResult<List<RateResponse>>> GetUserRates(string userId, int pageNumber = 1, int pageSize = 10);
    Task<ApiResult<List<RateResponse>>> GetMyRates(int? placeId, int pageNumber = 1, int pageSize = 10);
    Task<ApiResult<RateResponse>> GetRate(string rateId);
    Task<ApiResult<RateResponse>> AddRate(RateRequest model);
    Task<ApiResult<RateEditRequest>> EditRate(int rateId, RateEditRequest model);
    Task<ApiResult<string>> DeleteRate(int rateId);
}