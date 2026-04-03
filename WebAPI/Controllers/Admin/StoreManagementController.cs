using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.StoreDTOs;
using Application_Layer.Services;
using Application_Layer.Services.Impl;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Common;

namespace WebAPI.Controllers.Admin
{
    public class StoreManagementController : AppControllerBase
    {
        private readonly IStoreManagementService _storeService;

        public StoreManagementController(IStoreManagementService storeService)
        {
            _storeService = storeService;
        }

        [Authorize(Roles = "Admin")]

        [HttpGet(Routing.Stores.GetAll)]
        public async Task<IActionResult> GetAllAsync([FromQuery] StoreFilterDto filterDto)
        {
            var result = await _storeService.GetStoreAllAsync(filterDto);
            return Response(result);
        }
        [Authorize(Roles = "Admin")]

        [HttpGet(Routing.Stores.Statistics)]
        public async Task<IActionResult> GetStatisticsAsync()
        {
            var result = await _storeService.GetStatusTotalPlase();
            return Response(result);
        }

        [Authorize(Roles = "Admin")]

        [HttpPatch(Routing.Stores.Suspend)]
        public async Task<IActionResult> SuspendAsync(int placeId)
        {
            var result = await _storeService.SuspendStore(placeId);
            return Response(result);
        }

        [Authorize(Roles = "Admin")]

        [HttpPatch(Routing.Stores.Activate)]
        public async Task<IActionResult> ActivateAsync(int placeId)
        {
            var result = await _storeService.ActivateStore(placeId);
            return Response(result);
        }

        [Authorize(Roles = "Admin")]

        [HttpDelete(Routing.Stores.Delete)]
        public async Task<IActionResult> DeleteAsync(int placeId)
        {
            var result = await _storeService.DeleteStore(placeId);
            return Response(result);
        }

        [Authorize(Roles = "Admin")]

        [HttpPut(Routing.Stores.ChangeStatus)]
        public async Task<IActionResult> ChangeStatusAsync([FromBody] ChangeStoreStatusDto dto)
        {
            var result = await _storeService.ChangeStoreStatus(dto.Id, dto.Status);
            return Response(result);
        }




    }
}