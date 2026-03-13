using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.DashboardDTOs.AdminDashboardController;

namespace Application_Layer.Services
{
    public interface IAdminDashboardService
    {
        Task<ApiResponse<StatesDto>> OverviewStates();
        Task<ApiResponse<RequestListResponse>> LastOrder();


    }
}
