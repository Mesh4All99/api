using Application_Layer.Models;
using Application_Layer.Models.SendDTO.FavouriteController;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class FavouriteService(IHttpContextAccessor contextAccessor, UserManager<User> userManager, ApplicationDbContext context) :IFavouriteService
{
    public async Task<ApiResult<List<UserFavourites>>> GetFavourites(int pageNumber, int pageSize)
    {
        var claimsPrincipal = contextAccessor.HttpContext?.User;
        if (claimsPrincipal == null)
            return ApiResult<List<UserFavourites>>.Failure(new List<string>
                { "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" });
        
        var user = await userManager.GetUserAsync(claimsPrincipal);
        if (user == null)
            return ApiResult<List<UserFavourites>>.Failure(new List<string>
                { "الرجاء تسجيل الدخول لكي تتمكن من روية المفضلة." });
        if (user.Status == UserStatus.PendingDeletion)
        {
            return ApiResult<List<UserFavourites>>.Failure(new List<string> {"لايمكنك روية المفضلة إلا بعد إعادة تنشيط الحساب"});
        }
        var places = await context.Favourites
            .Where(x => x.UserId == user.Id)
            .OrderByDescending(x =>x.FavouritedAt)
            .Select(x => new UserFavourites
            {
                PlaceId = x.PlaceId,
                PlaceName = x.Place.PlaceName,
                City = x.Place.City,
                Location = x.Place.Address!,
                FavouritedAt = x.FavouritedAt,
            }).Take((pageNumber - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        
        return ApiResult<List<UserFavourites>>.Success(places);
    }

    public async Task<ApiResult<string>> AddToFavourite(int placeId)
    {
        var claimsPrincipal = contextAccessor.HttpContext?.User;
        if (claimsPrincipal == null)
            return ApiResult<string>.Failure(new List<string>
                { "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" });
        
        var user = await userManager.GetUserAsync(claimsPrincipal);
        if (user == null)  return ApiResult<string>.Failure(new List<string>
            { "الشخص المطلوب غير موجود" });
        var place = context.Places.FirstOrDefault(x => x.PlaceId == placeId);
        var favourite = context.Favourites.Where(x =>x.UserId == user.Id)
            .FirstOrDefault(x => x.PlaceId == placeId);
        
        if (place == null) return ApiResult<string>.Failure(new List<string> { "لم يتم إجاد المحل" });

        if (favourite != null) return ApiResult<string>.Failure(new List<string> { "هذا المحل مضاف بالفعل!" });
        context.Favourites.Add(new Favourite
        {
            PlaceId = placeId,
            UserId = user.Id,
            FavouritedAt = DateTime.UtcNow,
            User =  user,
            Place = place
        });
        if (await context.SaveChangesAsync() <= 0)
            return ApiResult<string>.Failure(new List<string> { "لم يتم إضافة المحل للمفضلة" });
        return ApiResult<string>.Success("");
    }

    public async Task<ApiResult<string>> RemoveFromFavourite(int placeId)
    {
        var claimsPrincipal = contextAccessor.HttpContext?.User;
        if (claimsPrincipal == null)
            return ApiResult<string>.Failure(new List<string>
                { "لم نتمكن من إجاد معلومات الشخص المطلوب تأكد مرة اخرى وعاود المحاولة" });
        
        var user = await userManager.GetUserAsync(claimsPrincipal);
        if (user == null)  return ApiResult<string>.Failure(new List<string>
            { "الشخص المطلوب غير موجود" });
        var place = await context.Favourites.Where(x => x.PlaceId == placeId)
            .FirstOrDefaultAsync(x => x.UserId == user.Id);
        if (place == null) return ApiResult<string>.Failure(new List<string> { "لم يتم إجاد المحل إما ان المحل نفسه قد حذف او انك حذفت المحل من المفضلة بالفعل!" });
        
        context.Favourites.Remove(place);
        
        if (await context.SaveChangesAsync() <= 0)
            return ApiResult<string>.Failure(new List<string> { "لم يتم حذف المحل للمفضلة" });
        return ApiResult<string>.Success("");
    }
}