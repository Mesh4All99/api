using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.StoreDTOs;
using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services
{
    public interface IStoreManagementService
    {


        Task<ApiResponse<string>> DeleteStore(int placeID);
        Task<ApiResponse<string>> ChangeStoreStatus(int id, PlaceStatus status);
        Task<ApiResponse<SuspendAndActivateStoreDto>> ActivateStore(int placeID);
        Task<ApiResponse<SuspendAndActivateStoreDto>> SuspendStore(int placeId);
        Task<ApiResponse<StoreStatusTotalPlaseDto>> GetStatusTotalPlase();
        Task<ApiResponse<PaginatedResult<StoreResponsDto>>> GetStoreAllAsync(StoreFilterDto filterDto);


    }

}
