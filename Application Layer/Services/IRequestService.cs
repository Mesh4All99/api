using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.RequestDTOs;

namespace Application_Layer.Services
{
    public interface IRequestService
    {
        Task<Ardalis.Result.Result<PaginatedResult<RequestResponsDto>>> GetRequestOrdersAsync(RequestFilterDto filterDto);
        Task<Ardalis.Result.Result<RequestAcceptOrderDto>> AcceptOrderAsync(int orderId);
        Task<Ardalis.Result.Result<RequestRejectOrderDto>> RejectOrderAsync(int orderId, string Reason);


    }
}
