using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard;
using Application_Layer.Models.ReciveDTOs.PlaceController;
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
    public class PlaceManagementController : ControllerBase
    {


        private readonly IOwnerDashboardService _ownerDashboardService;

        public PlaceManagementController(IOwnerDashboardService ownerDashboardService)
        {
            _ownerDashboardService = ownerDashboardService;
        }

       // [Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]

        [HttpGet(Routing.OwnerPlaces.GetAll)]
        public async Task<Result<PaginatedResult<ResponsePlaseOwnerDto>>> GetAllPlaces([FromQuery] OwnerDashbordFilter filter)
        {
            return await _ownerDashboardService.GetPlaseAllAsync(filter);

        }



        [Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]
        [HttpGet(Routing.OwnerPlaces.GetDirectorates)]
        public  Task<Result<List<DirectorateDto>>> DirectorateGetAll()
        {
            return _ownerDashboardService.GetDirectorateAllAsync();
        }


       // [Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]

        [HttpGet(Routing.OwnerPlaces.Details)]
        public async Task<Result<DetailsPlaceOwnerDto>> DetailsPlaces(int id)
        {
            return await _ownerDashboardService.DetailsPlaceAsync(id);
        }

        //[Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]

        [HttpPost(Routing.OwnerPlaces.Create)]
        public async Task<Result<CreatePlaceOwnerDto>> CreatePlace([FromForm] CreatePlaceOwnerDto dto)
        {
            return await _ownerDashboardService.CreatePlaceAsync(dto);
        }
        //[Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]

        [HttpPut(Routing.OwnerPlaces.Update)]
        public async Task<Result<UpdatePlaceOwnerDto>> UpdatePlace(int id, [FromBody] UpdatePlaceOwnerDto dto)
        {
            return await _ownerDashboardService.UpdatePlaceAsync(id, dto);

        }


        //[HttpPut(Routing.OwnerPlaces.UpdateRequset)]
        //public async Task<IActionResult> UpdateRequset(int id, [FromBody] UpdatePlaceOwnerDto dto)
        //{
        //    var result = await _ownerDashboardService.UpdatePlaceAsync(id, dto);
        //    return Response(result);
        //}

      //  [Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]

        [HttpDelete(Routing.OwnerPlaces.Delete)]
        public async Task<Result<string>> DeletePlace(int id)
        {
            return await _ownerDashboardService.DeletePlaceAsync(id);

        }


    }
}
