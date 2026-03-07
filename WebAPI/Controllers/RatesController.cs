using Application_Layer.Models.ReciveDTOs.RateController;
using Application_Layer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class RatesController(IRateService rateService) : ControllerBase
{
    [HttpGet("GetUserRates")]
    public async Task<IActionResult> GetAllRates(string userId, int pageNumber = 1, int pageSize = 10)
    {
        var result = await rateService.GetUserRates(userId,pageNumber,pageSize);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result);
    }
    [Authorize(Roles = "User")]
    [HttpGet("GetMyRates")]
    public async Task<IActionResult> GetMyRates(int? placeId,int pageNumber = 1, int pageSize = 10)
    {
        var result = await rateService.GetMyRates(placeId,pageNumber,pageSize);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result);
    }
    [HttpGet("GetRate/{rateId}")]
    public async Task<IActionResult> GetRate(string rateId)
    {
        var result = await rateService.GetRate(rateId);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result);
    }
    [Authorize(Roles = "User")]
    [HttpPost("AddRate")]
    public async Task<IActionResult> AddRate([FromBody]RateRequest model)
    {
        var result = await rateService.AddRate(model);
        if(!result.Succeeded) return BadRequest(result.Errors);
        return StatusCode(201);
    }
    [Authorize(Roles = "User,Admin")]
    [HttpPatch("UpdateRate/{rateId}")]
    public async Task<IActionResult> EditRate(int rateId, RateEditRequest model)
    {
        var result = await rateService.EditRate(rateId, model);
        if(!result.Succeeded)return  BadRequest(result.Errors);
        return Ok(model);
    }
    [Authorize(Roles = "User,Admin")]
    [HttpDelete("DeleteRate/{rateId}")]
    public async Task<IActionResult> DeleteRate(int rateId)
    {
        var result = await rateService.DeleteRate(rateId);
        if(!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }
}