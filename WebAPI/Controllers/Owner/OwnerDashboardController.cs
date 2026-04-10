using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Common;

namespace WebAPI.Controllers.Owner
{
    [ApiController]

    public class OwnerDashboardController : ControllerBase
    {


        private readonly IOwnerDashboardService _ownerDashboardService;

        public OwnerDashboardController(IOwnerDashboardService ownerDashboardService)
        {
            _ownerDashboardService = ownerDashboardService;
        }
       // [Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]
        [HttpGet(Routing.OwnerDashboard.Statistics)]
        public async Task<Result<StatesOwnerDto>> GetStatistics()
        {
            return await _ownerDashboardService.StatusPlace();

        }
       // [Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]

        [HttpGet(Routing.OwnerPlaces.GetAll)]
        public async Task<Result<PaginatedResult<ResponsePlaseOwnerDto>>> GetAllPlaces([FromQuery] OwnerDashbordFilter filter)
        {
            return await _ownerDashboardService.GetPlaseAllAsync(filter);

        }



    }
}
