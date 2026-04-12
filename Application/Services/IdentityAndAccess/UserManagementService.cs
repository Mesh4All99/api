using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto;
using Ardalis.Result;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using static Application_Layer.Helper.Routing;

namespace Application_Layer.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<Role> _roleManager;
        private readonly UserManager<User> _userManager;


        public UserManagementService(ApplicationDbContext context, RoleManager<Role> roleManager, UserManager<User> userManager = null)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
        }


        public async Task<Result<CreateNewUserDto>> CreateNewUserAsync(CreateNewUserDto model)
        {
            var userByUsername = await _userManager.FindByNameAsync(model.Username);
            if (userByUsername != null)
                return Result.Error("ÇÓã ÇáãÓÊÎÏã åĞÇ ãÍÌæÒ ãÓÈŞÇğ¡ ÇÎÊÑ ÇÓãÇğ ÂÎÑ.");

            var userByEmail = await _userManager.FindByEmailAsync(model.Email);
            if (userByEmail != null)
                return Result.Error("åĞÇ ÇáÈÑíÏ ÇáÅáßÊÑæäí ãÓÌá áÏíäÇ ÈÇáİÚá.");

            var roleName = model.UserType.ToString();
            var roleExists = await _roleManager.RoleExistsAsync(roleName);
            if (!roleExists)
                return Result.Error("äæÚ ÇáãÓÊÎÏã ÇáãÎÊÇÑ ÛíÑ ãÚÑİ İí ÇáäÙÇã.");

            var user = new User
            {
                UserName = model.Username,
                Email = model.Email,
                PhoneNumber = model.Phone,
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow,
                RoleId = (await _roleManager.FindByNameAsync(roleName)).Id
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                return Result.Error(result.Errors.FirstOrDefault()?.Description ?? "ÍÏË ÎØÃ ÃËäÇÁ ÅäÔÇÁ ÇáÍÓÇÈ");
            }

            await _userManager.AddToRoleAsync(user, roleName);

            return Result.Success(model);
        }



        public async Task<Result<PaginatedResult<UserManegeResponse>>> GetAllAsync(UserFilterDto filterDto)
        {
            var Quere = _context.Users.AsNoTracking();

            if (!string.IsNullOrEmpty(filterDto.Search))
            {
                Quere = Quere.Where(x => EF.Functions.Like(x.UserName, $"%{filterDto.Search}%")|| EF.Functions.Like(x.Email, $"%{filterDto.Search}%"));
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
                    CreatedAt = x.CreatedAt,
                    Avatar = x.Avatar,
                    
                }).ToList();

            var pagination = PaginatedResult<UserManegeResponse>.Sucess(users, RatingCount, page, pageSize);

            return Result<PaginatedResult<UserManegeResponse>>.Success(pagination, "Êã ÌáÈ ÈíÇäÇÊ");


        }
        public async Task<Result<SuspendAndActivateUserDto>> SuspendUserAsync(string UserID)
        {
            var User = await _context.Users.FirstOrDefaultAsync(p => p.Id == UserID);

            if (User == null)
            {
                return Result<SuspendAndActivateUserDto>.NotFound( "ÇáãÓÊÎÏã ÛíÑ ãæÌæÏ");
            }
            if (User.Status == UserStatus.Suspended)
            {
                return Result<SuspendAndActivateUserDto>.Conflict( "åĞÇ ÇáãÓÊÎÏã ãÚáŞ ÈÇáİÚá");
            }

            User.Status = UserStatus.Suspended;
            try
            {
                await _context.SaveChangesAsync();

                return Result<SuspendAndActivateUserDto>.Success(new SuspendAndActivateUserDto
                {
                    UserID = User.Id
                }, "Êã ÊÚáíŞ ÇáãÍá ÈäÌÇÍ");
            }
            catch (Exception ex)
            {
                return Result<SuspendAndActivateUserDto>.Error( "ÍÏË ÎØÃ ÃËäÇÁ ÊÍÏíË ÍÇáÉ ÇáãÓÊÎÏã");
            }
        }
        public async Task<Result<SuspendAndActivateUserDto>> ActivateUserAsync(string UserId)
        {
            var Users = await _context.Users.FirstOrDefaultAsync(p => p.Id == UserId);
            if (Users == null)
            {
                return Result<SuspendAndActivateUserDto>.NotFound("ÇáãÓÊÎÏã ÛíÑ ãæÌæÏ");
            }

            if (Users.Status == UserStatus.Active)
            {
                return Result<SuspendAndActivateUserDto>.Conflict("ÇáãÓÊÎÏã äÔØ ÈÇáİÚá");
            }

            Users.Status = UserStatus.Active;

            try
            {
                await _context.SaveChangesAsync();

                return Result<SuspendAndActivateUserDto>.Success(new SuspendAndActivateUserDto
                {
                    UserID = Users.Id
                }, "Êã ÊäÔíØ ÇáãÍá ÈäÌÇÍ");
            }
            catch (Exception)
            {
                return Result<SuspendAndActivateUserDto>.Error("ÍÏË ÎØÃ ÃËäÇÁ ãÍÇæáÉ ÇáÊäÔíØ");
            }
        }
        public async Task<Result<string>> ChangeUserStatusAsync(int userId, UserStatus newStatus)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return Result<string>.NotFound( "ÇáãÓÊÎÏã ÛíÑ ãæÌæÏ");
            }
            user.Status = newStatus;
            await _context.SaveChangesAsync();
            return Result<string>.Success("Êã ÊÛííÑ ÍÇáÉ ÇáãÓÊÎÏã ÈäÌÇÍ");

        }






    }
}
