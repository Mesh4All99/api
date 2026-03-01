using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.ReciveDTOs.PlaceController;
using Application_Layer.Models.SendDTO.CategoryController;
using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Entities;
using Persistence_Layer.Persistence;

namespace Application_Layer.MappingProfile;

public static class DtoMapper
{
    public static MainPagePlacesDto MapToPlaceDto(this PlaceDetails model)
    {
        return new MainPagePlacesDto()
        {
            Name = model.PlaceName,
            Type = model.Type,
            Address =  model.Address!,
            AverageRating = model.Place!.Rates.Average(r => r.RateValue),
            ImageUrl = model.Images!.Select(x => x.ImageUrl).FirstOrDefault(),
        };
    }

    public static CategoriesPageDto MapToCategoriesPageRequest(this PlaceDetails model)
    {
        return new CategoriesPageDto()
        {
            Name = model.PlaceName,
            Address = model.Address,
            AverageRating = model.Place!.Rates.Average(r => r.RateValue),
            ImageUrl = model.Images!.FirstOrDefault()!.ImageUrl,
            TotalReviews = model.Place.Rates.Count
        };
    }

    public static SendCategoriesDto MapToSendAllCategoriesDto(this Category model)
    {
        return new SendCategoriesDto()
        {
            CategoryId = model.CategoryId,
            CategoryName = model.CategoryName,
        };
    }

    public static Category MapCategoryDtoToCategory(this AddCategoryModelDto model)
    {
        return new Category()
        {
            CategoryName = model.CategoryName,
        };
    }

    public static UserRate MapToUserRate(this Rate model)
    {
        return new UserRate()
        {
            UserName = model.User.UserName!,
            Rate = model.RateValue,
            Note = model.Note,
            CreatedAt = model.CreatedAt,
            UserImage = model.User.Avatar!
        };
    }
}