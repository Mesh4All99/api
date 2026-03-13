using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace Application_Layer.Services.Impl
{
    public class UserManagementService : IUserManagementService
    {
        private readonly ApplicationDbContext _context;
        public UserManagementService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<ApiResponse<PaginatedResult<UserManegeResponse>>> GetAllAsync(UserFilterDto filterDto)
        {
            var Quere = _context.Users.AsNoTracking();

            if (!string.IsNullOrEmpty(filterDto.Search))
            {
                Quere = Quere.Where(x => EF.Functions.Like(x.UserName, $"%{filterDto.Search}%"));
            }
            if (filterDto.Status.HasValue)
            {
                Quere = Quere.Where(x => x.Status == filterDto.Status.Value);
            }




            var page = filterDto.Page <= 0 ? 1 : filterDto.Page;
            var pageSize = filterDto.PageSize <= 0 ? 10 : filterDto.PageSize;


            var RatingCount = await Quere.CountAsync();

            var users = Quere.Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new UserManegeResponse
                {
                    ID=x.Id,
                    Name = x.UserName,
                    Email = x.Email,
                    Rating = x.Rates.Count(),
                    Status = x.Status,
                    CreatedAt = x.CreatedAt
                }).ToList();

            var pagination = PaginatedResult<UserManegeResponse>.Sucess(users, RatingCount, page, pageSize);

            return ApiResponse<PaginatedResult<UserManegeResponse>>.Success(pagination, "تم جلب بيانات");


        }
        public async Task<ApiResponse<SuspendAndActivateUserDto>> SuspendUserAsync(string UserID)
        {
            var User = await _context.Users.FirstOrDefaultAsync(p => p.Id == UserID);

            if (User == null)
            {
                return ApiResponse<SuspendAndActivateUserDto>.Error(HttpStatusCode.NotFound, "المستخدم غير موجود");
            }
            if (User.Status == UserStatus.Suspended)
            {
                return ApiResponse<SuspendAndActivateUserDto>.Error(HttpStatusCode.BadRequest, "هذا المستخدم معلق بالفعل");
            }

            User.Status = UserStatus.Suspended;
            try
            {
                await _context.SaveChangesAsync();

                return ApiResponse<SuspendAndActivateUserDto>.Success(new SuspendAndActivateUserDto
                {
                    UserID = User.Id
                }, "تم تعليق المحل بنجاح");
            }
            catch (Exception ex)
            {
                return ApiResponse<SuspendAndActivateUserDto>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء تحديث حالة المستخدم");
            }
        }
        public async Task<ApiResponse<SuspendAndActivateUserDto>> ActivateUserAsync(string UserId)
        {
            var Users = await _context.Users.FirstOrDefaultAsync(p => p.Id == UserId);
            if (Users == null)
            {
                return ApiResponse<SuspendAndActivateUserDto>.Error(HttpStatusCode.NotFound, "المحل غير موجود");
            }

            if (Users.Status == UserStatus.Active)
            {
                return ApiResponse<SuspendAndActivateUserDto>.Error(HttpStatusCode.BadRequest, "المحل نشط بالفعل");
            }

            Users.Status = UserStatus.Active;

            try
            {
                await _context.SaveChangesAsync();

                return ApiResponse<SuspendAndActivateUserDto>.Success(new SuspendAndActivateUserDto
                {
                    UserID = Users.Id
                }, "تم تنشيط المحل بنجاح");
            }
            catch (Exception)
            {
                return ApiResponse<SuspendAndActivateUserDto>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء محاولة التنشيط");
            }
        }
        public async Task<ApiResponse<string>> ChangeUserStatusAsync(int userId, UserStatus newStatus)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return ApiResponse<string>.Error(System.Net.HttpStatusCode.BadRequest, "المستخدم غير موجود");
            }
            user.Status = newStatus;
            await _context.SaveChangesAsync();
            return ApiResponse<string>.Success("تم تغيير حالة المستخدم بنجاح");

        }
    }
}
