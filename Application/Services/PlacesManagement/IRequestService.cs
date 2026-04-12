using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.RequestDTOs;
using Ardalis.Result;

namespace Application_Layer.Services
{
    public interface IRequestService
    {
        Task<Result<PaginatedResult<RequestResponsDto>>> GetRequestOrdersAsync(RequestFilterDto filterDto);
        Task<Result<RequestAcceptOrderDto>> AcceptOrderAsync(int orderId);
        Task<Result<RequestRejectOrderDto>> RejectOrderAsync(int orderId, string Reason);
        Task<Result<RequestDetailsDto>> RequestDetails(int RequestID);


    }
}
