using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto;
using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services
{
    public interface IUserManagementService
    {
        Task<ApiResponse<string>> ChangeUserStatusAsync(int userId, UserStatus newStatus);
        Task<ApiResponse<SuspendAndActivateUserDto>> ActivateUserAsync(string UserId);
        Task<ApiResponse<SuspendAndActivateUserDto>> SuspendUserAsync(string UserID);
        Task<ApiResponse<PaginatedResult<UserManegeResponse>>> GetAllAsync(UserFilterDto filterDto);




    }
}
