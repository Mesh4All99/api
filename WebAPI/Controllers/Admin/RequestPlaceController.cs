using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.RequestDTOs;
using Application_Layer.Services;
using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Common;

namespace WebAPI.Controllers.Admin
{
    [ApiController]

    public class RequestPlaceController : ControllerBase
    {


        private readonly IRequestService _requestService;
        public RequestPlaceController(IRequestService requestService)
        {
            _requestService = requestService;
        }

       // [Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpGet(Routing.Requests.GetAll)]
        public async Task<Result<PaginatedResult<RequestResponsDto>>> GetAllRequestAsync([FromQuery] RequestFilterDto filterDto)
        {
            return await _requestService.GetRequestOrdersAsync(filterDto);

        }

       // [Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpPut(Routing.Requests.Accept)]
        public async Task<Result<RequestAcceptOrderDto>> AcceptAsync(int orderId)
        {
            return await _requestService.AcceptOrderAsync(orderId);

        }


        //[Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpPut(Routing.Requests.Reject)]
        public async Task<Result<RequestRejectOrderDto>> RejectAsync(int orderId,string Reason)
        {
            return await _requestService.RejectOrderAsync(orderId, Reason);

        }





      //  [Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpGet("RequestDetails/{id:int}")]
        public async Task<Result<RequestDetailsDto>> RequestDetails(int Id)
        {
            return await _requestService.RequestDetails(Id);

        }





    }
}
