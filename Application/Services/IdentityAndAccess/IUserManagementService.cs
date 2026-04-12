using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto;
using Ardalis.Result;
using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services
{
    public interface IUserManagementService
    {
        Task<Result<string>> ChangeUserStatusAsync(int userId, UserStatus newStatus);
        Task<Result<SuspendAndActivateUserDto>> ActivateUserAsync(string UserId);
        Task<Result<SuspendAndActivateUserDto>> SuspendUserAsync(string UserID);
        Task<Result<PaginatedResult<UserManegeResponse>>> GetAllAsync(UserFilterDto filterDto);
        Task<Result<CreateNewUserDto>> CreateNewUserAsync(CreateNewUserDto model);




    }
}
