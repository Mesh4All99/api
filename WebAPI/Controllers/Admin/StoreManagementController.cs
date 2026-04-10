using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.ReciveDTOs.StoreDTOs;
using Application_Layer.Services;
using Application_Layer.Services.Impl;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Common;

namespace WebAPI.Controllers.Admin
{
    [ApiController]

    public class StoreManagementController : ControllerBase
    {
        private readonly IStoreManagementService _storeService;

        public StoreManagementController(IStoreManagementService storeService)
        {
            _storeService = storeService;
        }

        //[Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpGet(Routing.Stores.GetAll)]
        public async Task<Result<PaginatedResult<StoreResponsDto>>> GetAllAsync([FromQuery] StoreFilterDto filterDto)
        {
            return await _storeService.GetStoreAllAsync(filterDto);

        }
        //[Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpGet(Routing.Stores.Statistics)]
        public async Task<Result<StoreStatusTotalPlaseDto>> GetStatisticsAsync()
        {
            return await _storeService.GetStatusTotalPlase();

        }

        //[Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpPatch(Routing.Stores.Suspend)]
        public async Task<Result<SuspendAndActivateStoreDto>> SuspendAsync(int placeId)
        {
            return await _storeService.SuspendStore(placeId);

        }

       // [Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpPatch(Routing.Stores.Activate)]
        public async Task<Result<SuspendAndActivateStoreDto>> ActivateAsync(int placeId)
        {
            return await _storeService.ActivateStore(placeId);
        }
       // [Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpDelete(Routing.Stores.Delete)]
        public async Task<Result<string>> DeleteAsync(int placeId)
        {
            return await _storeService.DeleteStore(placeId);
        }

       // [Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpPut(Routing.Stores.ChangeStatus)]
        public async Task<Result<string>> ChangeStatusAsync([FromBody] ChangeStoreStatusDto dto)
        {
            return await _storeService.ChangeStoreStatus(dto.Id, dto.Status);

        }




    }
}