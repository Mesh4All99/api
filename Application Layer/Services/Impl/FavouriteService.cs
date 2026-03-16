using System.Globalization;
using Application_Layer.Models.SendDTO.FavouriteController;
using Ardalis.Result;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class FavouriteService(ApplicationDbContext context, ICurrentUserService currentUser) :IFavouriteService
{
    public async Task<Result<List<UserFavourites>>> GetFavourites(int pageNumber, int pageSize)
    {
        var user = await currentUser.GetUserAsync();
        if (user == null) return Result<List<UserFavourites>>.Unauthorized("Authentication required.");
        if (user.Status == UserStatus.PendingDeletion)
        {
            return Result<List<UserFavourites>>.Forbidden("Account is deactivated. Reactivate to view favorites.");
        }
        var places = await context.Favourites
            .Include(x => x.Place)
            .ThenInclude(x => x.SubCategory)
            .Where(x => x.UserId == user.Id)
            .OrderByDescending(x =>x.FavouritedAt)
            .Select(x => new UserFavourites
            {
                PlaceId = x.PlaceId,
                PlaceName = x.Place.PlaceName,
                Subcategory = x.Place.SubCategory.Name,
                Images = x.Place.Images!.Any() ? x.Place.Images!.Select(n => n.ImageUrl).ToList() : new List<string>(),
                AverageRating = x.Place.Rates.Average(r => r.RateValue).ToString("F1"),
                City = x.Place.City,
                Location = x.Place.Address!,
                FavouritedAt = x.FavouritedAt,
            }).Skip((pageNumber - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        
        return Result<List<UserFavourites>>.Success(places);
    }

    public async Task<Result> AddToFavourite(int placeId)
    {
        var user = await currentUser.GetUserAsync();
        if (user == null) return Result.Unauthorized();
    
        var placeExists = await context.Places.AnyAsync(x => x.PlaceId == placeId);
        if (!placeExists) 
            return Result.NotFound("The requested place was not found.");

        var isAlreadyFavourite = await context.Favourites
            .AnyAsync(x => x.UserId == user.Id && x.PlaceId == placeId);

        if (isAlreadyFavourite) 
            return Result.Conflict("This place is already in your favourites.");

        var newFavourite = new Favourite
        {
            PlaceId = placeId,
            UserId = user.Id,
            FavouritedAt = DateTime.UtcNow
        };
    
        context.Favourites.Add(newFavourite);
    
        if (await context.SaveChangesAsync() > 0)
        {
            return Result.Success(); 
        }

        return Result.Error("An error occurred while adding to favourites.");
    }

    public async Task<Result<string>> RemoveFromFavourite(int placeId)
    {
        var user = await currentUser.GetUserAsync();
        if (user == null) return Result<string>.Unauthorized("Authentication required.");
        
        var place = await context.Favourites.Where(x => x.PlaceId == placeId)
            .FirstOrDefaultAsync(x => x.UserId == user.Id);
        
        if (place == null) 
            return Result.NotFound("The requested place was not found.");
        
        context.Favourites.Remove(place);
        
        if (await context.SaveChangesAsync() <= 0)
            return Result<string>.Error("Could not save to database.");
        return Result<string>.Success("Deleted from favourites successfully");
    }
}