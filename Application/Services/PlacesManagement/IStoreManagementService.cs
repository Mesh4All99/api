using Application_Layer.Models.ReciveDTOs.StoreController;

namespace Application_Layer.Services.PlacesManagement
{
    public interface IStoreManagementService
    {


        Task<Result<string>> DeleteStore(int placeID);
        Task<Result<string>> ChangeStoreStatus(int id, PlaceStatus status);
        Task<Result<SuspendAndActivateStoreDto>> ActivateStore(int placeID);
        Task<Result<SuspendAndActivateStoreDto>> RejectedStore(int placeId);
        Task<Result<StoreStatusTotalPlaseDto>> GetStatusTotalPlase();
        Task<Result<PaginatedResult<StoreResponsDto>>> GetStoreAllAsync(StoreFilterDto filterDto);
        Task<Result<EditingForStoreDto>> EditingForStore(EditingForStoreDto dto);
        Task<Result<StoreDetailsForEditDto>> GetStoreForEdit(int placeId);


    }

}
