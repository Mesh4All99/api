using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard;
using Application_Layer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Common;

namespace WebAPI.Controllers.Owner
{
  
    public class OwnerDashboardController : AppControllerBase
    {


        private readonly IOwnerDashboardService _ownerDashboardService;

        public OwnerDashboardController(IOwnerDashboardService ownerDashboardService)
        {
            _ownerDashboardService = ownerDashboardService;
        }
        [Authorize(Roles = "Owner")]

        [HttpGet(Routing.OwnerDashboard.Statistics)]
        public async Task<IActionResult> GetStatistics()
        {
            var result = await _ownerDashboardService.StatusPlace();
            return Response(result);
        }
        [Authorize(Roles = "Owner")]

        [HttpGet(Routing.OwnerPlaces.GetAll)]
        public async Task<IActionResult> GetAllPlaces([FromQuery] OwnerDashbordFilter filter)
        {
            var result = await _ownerDashboardService.GetPlaseAllAsync(filter);
            return Response(result);
        }



    }
}
