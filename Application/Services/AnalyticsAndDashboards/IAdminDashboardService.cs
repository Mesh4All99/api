using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.DashboardDTOs.AdminDashboardController;
using Ardalis.Result;

namespace Application_Layer.Services
{
    public interface IAdminDashboardService
    {
        Task<Ardalis.Result.Result<StatesDto>> OverviewStates();
        Task<Ardalis.Result.Result<RequestListResponse>> LastOrder();


    }
}
