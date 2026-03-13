using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.RequestDTOs;
using Application_Layer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Common;

namespace WebAPI.Controllers.Admin
{

    public class RequestPlaceController : AppControllerBase
    {


        private readonly IRequestService _requestService;
        public RequestPlaceController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        [Authorize(Roles = "Admin")]

        [HttpGet(Routing.Requests.GetAll)]
        public async Task<IActionResult> GetAllRequestAsync([FromQuery] RequestFilterDto filterDto)
        {
            var result = await _requestService.GetRequestOrdersAsync(filterDto);
            return Response(result);
        }

        [Authorize(Roles = "Admin")]

        [HttpPut(Routing.Requests.Accept)]
        public async Task<IActionResult> AcceptAsync(int orderId)
        {
            var result = await _requestService.AcceptOrderAsync(orderId);
            return Response(result);
        }


        [Authorize(Roles = "Admin")]

        [HttpPut(Routing.Requests.Reject)]
        public async Task<IActionResult> RejectAsync(int orderId,string Reason)
        {
            var result = await _requestService.RejectOrderAsync(orderId, Reason);
            return Response(result);
        }



    }
}
