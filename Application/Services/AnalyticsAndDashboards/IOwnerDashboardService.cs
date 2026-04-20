
namespace Application_Layer.Services.AnalyticsAndDashboards
{
    public interface IOwnerDashboardService
    {
        Task<Result<string>> DeletePlaceAsync(int id, string userId);

        Task<Result<UpdatePlaceOwnerDto>> UpdatePlaceAsync(int id, UpdatePlaceOwnerDto dto, string userId);

        Task<Result<CreatePlaceOwnerDto>> CreatePlaceAsync(CreatePlaceOwnerDto dto, string userId);

        Task<Result<PaginatedResult<ResponsePlaseOwnerDto>>> GetPlaseAllAsync(OwnerDashbordFilter filter);
        Task<Result<DetailsPlaceOwnerDto>> DetailsPlaceAsync(int id);
        Task<Result<RejectedDetailsOwnerDto>> RejectedDetailsOwnerAsync(int id);

        Task<Result<List<DirectorateDto>>> GetDirectorateAllAsync();


        Task<Result<StatesOwnerDto>> StatusPlace();


    }
}
