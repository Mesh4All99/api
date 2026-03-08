using Application_Layer.MappingProfile;
using Application_Layer.Models;
using Application_Layer.Models.ReciveDTOs.RateController;
using Application_Layer.Models.SendDTO.RateController;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class RateService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context, UserManager<User> userManager) : IRateService
{
    public async Task<ApiResult<List<RateResponse>>> GetUserRates(string userId, int pageNumber = 1, int pageSize = 10)
    {
        var rates = await context.Rates.Include(x => x.Place)
            .ThenInclude(x => x.User)
            .Where(x => x.UserId == userId)
            .Where(x => x.User.Status == UserStatus.Active)
            .Select(x => new RateResponse
            {
                RateId = x.RateId,
                PlaceId = x.PlaceId,
                PlaceName = x.Place.PlaceName,
                RateValue = x.RateValue,
                CreatedAt = x.CreatedAt.ToString("yyyy/MM/dd"),
                Note = x.Note
            }).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return ApiResult<List<RateResponse>>.Success(rates);
    }
    public async Task<ApiResult<List<RateResponse>>> GetMyRates(int? placeId,int pageNumber = 1, int pageSize = 10)
    {
        var claimsPrincipal = httpContextAccessor.HttpContext?.User;
        var user = await userManager.GetUserAsync(claimsPrincipal!);
        
        var rates = context.Rates.Include(x => x.User)
            .Where(x => x.UserId == user!.Id)
            .Where(x => x.User.Status == UserStatus.Active);
        if (placeId != null)
        {
            rates = rates.Where(p => p.PlaceId == placeId);
        }

        var myRates = await rates.Select(x => new RateResponse
        {
            RateId = x.RateId,
            PlaceId = x.PlaceId,
            PlaceName = x.Place.PlaceName,
            RateValue = x.RateValue,
            CreatedAt = x.CreatedAt.ToString("yyyy/MM/dd"),
            Note = x.Note
        }).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return ApiResult<List<RateResponse>>.Success(myRates);

    }

    public async Task<ApiResult<RateResponse>> GetRate(string rateId)
    {
        var rate =  await context.Rates.Include(x => x.Place)
            .ThenInclude(x=> x.User)
            .Where(x=>x.User.Status == UserStatus.Active)
            .FirstOrDefaultAsync(x => x.RateId.ToString() == rateId);
        if (rate == null) return ApiResult<RateResponse>.Failure(new List<string> { "لم يتم إجاد التقييم او ان حساب الشخص المطلوب معطل." });
        
        return ApiResult<RateResponse>.Success(rate.MapToRateResponse());
    }
    public async Task<ApiResult<RateResponse>> AddRate(RateRequest model)
    {
        var claimPrincipal = httpContextAccessor.HttpContext?.User;
        var request = httpContextAccessor.HttpContext?.Request;
        var user =  await userManager.GetUserAsync(claimPrincipal!);
        
        if (!claimPrincipal!.Identity!.IsAuthenticated || user == null)
        {
            return ApiResult<RateResponse>.Failure(new List<string>
            {
                "الرجاء تسجيل الدخول لكي يتسنى لك إضافة تقييم جديد",
                $"تسجيل الدخول: {request?.Scheme}://{request?.Host}/login",
                $"التسجيل: {request?.Scheme}://{request?.Host}/Register"
            });
        }

        var places = context.Places
            .Where(p => p.PlaceId == model.PlaceId);
        if (!places.Any()) return ApiResult<RateResponse>.Failure(new List<string>{"لم يتم إجاد المحل بالاي دي المعطى."});
        
           var userRates = context.Rates
               .Where(x =>x.PlaceId == model.PlaceId)
               .Where(p => p.UserId == user.Id);
       if (userRates.Any())
        {
            return ApiResult<RateResponse>.Failure(new List<string>
            {
                "لقد قمت سابقاً بكتابة تقييم، الرجاء قم بتعديل التقييم السابق او قم بحذفه حتى يتسنى لك إضافة تقييم جديد."
            });
        }
        context.Rates.Add(new Rate
         {
             UserId = user.Id,
             RateValue = model.RateValue,
             Note =  model.Note,
             CreatedAt = DateTime.UtcNow,
             PlaceId = model.PlaceId,
         });
         if (await context.SaveChangesAsync() <= 0)
         {
             return ApiResult<RateResponse>.Failure(new List<string>{"لم يتم حفظ التقييم. الرجاء المحاولة مرة اخرى. او تواصل مع الادارة."});
         };
         await context.SaveChangesAsync();
         return ApiResult<RateResponse>.Success(new RateResponse
         {
             PlaceId = model.PlaceId,
             RateValue = model.RateValue,
             Note = model.Note,
         });
    }

    public async Task<ApiResult<RateEditRequest>> EditRate(int rateId, RateEditRequest model)
    {
        var rate = await context.Rates.FindAsync(rateId);
        if (rate == null)
            return ApiResult<RateEditRequest>.Failure(new List<string>{ $"لم يتم إجاد التقييم بـــID:{rateId}" });
        rate.Note = model.Note;
        rate.RateValue = model.RateValue;
        if (await context.SaveChangesAsync() <= 0)
            return ApiResult<RateEditRequest>.Failure(new List<string>{ "لم يتم حفظ التعديل، لايوجد تعديل لكي يحفظ." });
        await context.SaveChangesAsync();
        return ApiResult<RateEditRequest>.Success(model);
    }
    public async Task<ApiResult<string>> DeleteRate(int rateId)
    {
        var rate = await context.Rates.FindAsync(rateId);
        if (rate == null)
            return ApiResult<string>.Failure(new List<string>{ $"لم يتم إجاد التقييم بـــID:{rateId}" });
        context.Rates.Remove(rate);
        if (await context.SaveChangesAsync() <= 0)
            return ApiResult<string>.Failure(new List<string> { "لم يتم الحذف" });
        await context.SaveChangesAsync();
        return ApiResult<string>.Success($"ID: {rateId}");
    }
}