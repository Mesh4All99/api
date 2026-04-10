using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Ardalis.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services
{
    public  interface IOwnerDashboardService
    {
       Task<Result<string>> DeletePlaceAsync(int id);

       Task<Result<UpdatePlaceOwnerDto>> UpdatePlaceAsync(int id, UpdatePlaceOwnerDto dto);

       Task<Result<CreatePlaceOwnerDto>> CreatePlaceAsync(CreatePlaceOwnerDto dto);

       Task<Result<PaginatedResult<ResponsePlaseOwnerDto>>> GetPlaseAllAsync(OwnerDashbordFilter filter);
       Task<Result<DetailsPlaceOwnerDto>> DetailsPlaceAsync(int id);
        Task<Result<List<DirectorateDto>>> GetDirectorateAllAsync();


       Task<Result<StatesOwnerDto>> StatusPlace();


    }
}
