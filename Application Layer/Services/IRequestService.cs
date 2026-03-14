using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.RequestDTOs;

namespace Application_Layer.Services
{
    public interface IRequestService
    {
        Task<ApiResponse<PaginatedResult<RequestResponsDto>>> GetRequestOrdersAsync(RequestFilterDto filterDto);
        Task<ApiResponse<RequestAcceptOrderDto>> AcceptOrderAsync(int orderId);
        Task<ApiResponse<RequestRejectOrderDto>> RejectOrderAsync(int orderId, string Reason);


    }
}
