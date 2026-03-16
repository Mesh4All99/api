using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services
{
    public  interface IOwnerDashboardService
    {
         Task<ApiResponse<string>> DeletePlaceAsync(int id);

       Task<ApiResponse<UpdatePlaceOwnerDto>> UpdatePlaceAsync(int id, UpdatePlaceOwnerDto dto);

       Task<ApiResponse<CreatePlaceOwnerDto>> CreatePlaceAsync(CreatePlaceOwnerDto dto);

       Task<ApiResponse<PaginatedResult<ResponsePlaseOwnerDto>>> GetPlaseAllAsync(OwnerDashbordFilter filter);
       Task<ApiResponse<DetailsPlaceOwnerDto>> DetailsPlaceAsync(int id);


       Task<ApiResponse<StatesOwnerDto>> StatusPlace();


    }
}
