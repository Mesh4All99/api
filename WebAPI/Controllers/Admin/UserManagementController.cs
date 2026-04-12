using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto;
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

    public class UserManagementController : ControllerBase
    {
        private readonly IUserManagementService _userService;

        public UserManagementController(IUserManagementService userService)
        {
            _userService = userService;
        }


      //  [Authorize(Roles = "Admin")]

        [TranslateResultToActionResult]

        [HttpGet(Routing.Users.GetAll)]
        public async Task<Result<PaginatedResult<UserManegeResponse>>> GetAllAsync([FromQuery] UserFilterDto filterDto)
        {
            return await _userService.GetAllAsync(filterDto);

        }
        //[Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpPatch(Routing.Users.Suspend)]
        public async Task<Result<SuspendAndActivateUserDto>> SuspendAsync(string userId)
        {
            return await _userService.SuspendUserAsync(userId);

        }
       // [Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpPatch(Routing.Users.Activate)]
        public async Task<Result<SuspendAndActivateUserDto>> ActivateAsync(string userId)
        {
            return await _userService.ActivateUserAsync(userId);

        }
        //[Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpPut(Routing.Users.ChangeStatus)]
        public async Task<Result<string>> ChangeStatusAsync([FromBody] ChangeUserStatusDto dto)
        {
            return await _userService.ChangeUserStatusAsync(dto.UserId, dto.Status);

        }



        //[Authorize(Roles = "Admin")]
        [TranslateResultToActionResult]

        [HttpPost("CreateNewUser")]
        public async Task<Result<CreateNewUserDto>> CreateNewUser([FromBody] CreateNewUserDto dto)
        {
            return await _userService.CreateNewUserAsync(dto);

        }




    }
}
