using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard;
using Ardalis.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services
{
    public  interface IOwnerDashboardService
    {
         Task<Ardalis.Result.Result<string>> DeletePlaceAsync(int id);

       Task<Ardalis.Result.Result<UpdatePlaceOwnerDto>> UpdatePlaceAsync(int id, UpdatePlaceOwnerDto dto);

       Task<Ardalis.Result.Result<CreatePlaceOwnerDto>> CreatePlaceAsync(CreatePlaceOwnerDto dto);

       Task<Ardalis.Result.Result<PaginatedResult<ResponsePlaseOwnerDto>>> GetPlaseAllAsync(OwnerDashbordFilter filter);
       Task<Ardalis.Result.Result<DetailsPlaceOwnerDto>> DetailsPlaceAsync(int id);


       Task<Ardalis.Result.Result<StatesOwnerDto>> StatusPlace();


    }
}
