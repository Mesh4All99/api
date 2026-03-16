using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto;
using Application_Layer.Services;
using Application_Layer.Services.Impl;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Common;

namespace WebAPI.Controllers.Admin
{
 
    public class UserManagementController : AppControllerBase
    {
        private readonly IUserManagementService _userService;

        public UserManagementController(IUserManagementService userService)
        {
            _userService = userService;
        }


        [Authorize(Roles = "Admin")]


        [HttpGet(Routing.Users.GetAll)]
        public async Task<IActionResult> GetAllAsync([FromQuery] UserFilterDto filterDto)
        {
            var result = await _userService.GetAllAsync(filterDto);
            return Response(result);
        }
        [Authorize(Roles = "Admin")]

        [HttpPatch(Routing.Users.Suspend)]
        public async Task<IActionResult> SuspendAsync(string userId)
        {
            var result = await _userService.SuspendUserAsync(userId);
            return Response(result);
        }
        [Authorize(Roles = "Admin")]

        [HttpPatch(Routing.Users.Activate)]
        public async Task<IActionResult> ActivateAsync(string userId)
        {
            var result = await _userService.ActivateUserAsync(userId);
            return Response(result);
        }
        [Authorize(Roles = "Admin")]

        [HttpPut(Routing.Users.ChangeStatus)]
        public async Task<IActionResult> ChangeStatusAsync([FromBody] ChangeUserStatusDto dto)
        {
            var result = await _userService.ChangeUserStatusAsync(dto.UserId, dto.Status);
            return Response(result);
        }


    }
}
