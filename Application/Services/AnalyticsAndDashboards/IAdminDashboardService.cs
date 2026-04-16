
namespace Application_Layer.Services
{
    public interface IAdminDashboardService
    {
        Task<Ardalis.Result.Result<StatesDto>> OverviewStates();
        Task<Ardalis.Result.Result<RequestListResponse>> LastOrder();


    }
}
