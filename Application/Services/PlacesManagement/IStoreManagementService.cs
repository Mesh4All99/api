using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.StoreDTOs;
using Ardalis.Result;
using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services
{
    public interface IStoreManagementService
    {


        Task<Result<string>> DeleteStore(int placeID);
        Task<Result<string>> ChangeStoreStatus(int id, PlaceStatus status);
        Task<Result<SuspendAndActivateStoreDto>> ActivateStore(int placeID);
        Task<Result<SuspendAndActivateStoreDto>> RejectedStore(int placeId);
        Task<Result<StoreStatusTotalPlaseDto>> GetStatusTotalPlase();
        Task<Result<PaginatedResult<StoreResponsDto>>> GetStoreAllAsync(StoreFilterDto filterDto);


    }

}
