using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard;
using Application_Layer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Common;

namespace WebAPI.Controllers.Owner
{
    
    public class PlaceManagementController : AppControllerBase
    {


        private readonly IOwnerDashboardService _ownerDashboardService;

        public PlaceManagementController(IOwnerDashboardService ownerDashboardService)
        {
            _ownerDashboardService = ownerDashboardService;
        }

        [Authorize(Roles = "Owner")]

        [HttpGet(Routing.OwnerPlaces.GetAll)]
        public async Task<IActionResult> GetAllPlaces([FromQuery] OwnerDashbordFilter filter)
        {
            var result = await _ownerDashboardService.GetPlaseAllAsync(filter);
            return Response(result);
        }


        [Authorize(Roles = "Owner")]

        [HttpGet(Routing.OwnerPlaces.Details)]
        public async Task<IActionResult> DetailsPlaces(int id)
        {
            var result = await _ownerDashboardService.DetailsPlaceAsync(id);
            return Response(result);
        }

        [Authorize(Roles = "Owner")]

        [HttpPost(Routing.OwnerPlaces.Create)]
        public async Task<IActionResult> CreatePlace([FromForm] CreatePlaceOwnerDto dto)
        {
            var result = await _ownerDashboardService.CreatePlaceAsync(dto);
            return Response(result);
        }
        [Authorize(Roles = "Owner")]

        [HttpPut(Routing.OwnerPlaces.Update)]
        public async Task<IActionResult> UpdatePlace(int id, [FromBody] UpdatePlaceOwnerDto dto)
        {
            var result = await _ownerDashboardService.UpdatePlaceAsync(id, dto);
            return Response(result);
        }


        //[HttpPut(Routing.OwnerPlaces.UpdateRequset)]
        //public async Task<IActionResult> UpdateRequset(int id, [FromBody] UpdatePlaceOwnerDto dto)
        //{
        //    var result = await _ownerDashboardService.UpdatePlaceAsync(id, dto);
        //    return Response(result);
        //}

        [Authorize(Roles = "Owner")]

        [HttpDelete(Routing.OwnerPlaces.Delete)]
        public async Task<IActionResult> DeletePlace(int id)
        {
            var result = await _ownerDashboardService.DeletePlaceAsync(id);
            return Response(result);
        }


    }
}
