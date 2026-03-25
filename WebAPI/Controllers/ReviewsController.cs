using Application_Layer.Models.ReciveDTOs.RateController;
using Application_Layer.Models.SendDTO.RateController;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ReviewsController(IRateService rateService) : ControllerBase
{
    [TranslateResultToActionResult]
    [HttpGet("GetUserRates")]
    public async Task<Result<List<RateResponse>>> GetAllRates(string userId, int pageNumber = 1, int pageSize = 10)
    {
        return await rateService.GetUserRates(userId,pageNumber,pageSize);
        
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User")]
    [HttpGet("GetMyRates")]
    public async Task<Result<List<RateResponse>>> GetMyRates(int? placeId,int pageNumber = 1, int pageSize = 10)
    {
        return await rateService.GetMyRates(placeId,pageNumber,pageSize);
        
    }
    
    
    [TranslateResultToActionResult]
    [HttpGet("GetRate/{rateId}")]
    public async Task<Result<RateResponse>> GetRate(string rateId)
    {
        return await rateService.GetRate(rateId);
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User")]
    [HttpPost("AddRate")]
    public async Task<Result<RateResponse>> AddRate([FromBody]RateRequest model)
    {
        await rateService.AddRate(model);
        return Result.Success();
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User,Admin")]
    [HttpPatch("UpdateRate/{rateId}")]
    public async Task<Result<RateEditRequest>> EditRate(int rateId, RateEditRequest model)
    {
        return await rateService.EditRate(rateId, model);
    }
    
    
    [TranslateResultToActionResult]
    [Authorize(Roles = "User,Admin")]
    [HttpDelete("DeleteRate/{rateId}")]
    public async Task<Result> DeleteRate(int rateId)
    {
        return await rateService.DeleteRate(rateId);
        
    }
}