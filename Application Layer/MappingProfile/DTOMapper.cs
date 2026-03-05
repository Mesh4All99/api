using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.SendDTO.CategoryController;
using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Entities;

namespace Application_Layer.MappingProfile;

public static class DtoMapper
{
    public static MainPage MapToPlaceDto(this PlaceDetails model)
    {
        return new MainPage
        {
            Id = model.PlaceDetailsId,
            Name = model.PlaceName,
            CategoryName = model.SubCategory.Category.CategoryName,
            Address =  model.Address!,
            AverageRating = model.Place!.Rates.Any() ? model.Place.Rates.Average(r => r.RateValue).ToString("F1") : "0.0",
            ImageUrl = model.Images!.Any() ? model.Images!.Select(x => x.ImageUrl).FirstOrDefault(): "",
            TotalReviews = model.Place.Rates.Count
        };
    }

    public static CategoryPageDTO MapToCategoriesPageRequest(this PlaceDetails model)
    {
        return new CategoryPageDTO
        {
            Id = model.PlaceDetailsId,
            Name = model.PlaceName,
            Address = model.Address,
            AverageRating = model.Place!.Rates.Any() ? model.Place.Rates.Average(r => r.RateValue) : 0.0,
            ImageUrl = model.Images!.Select(x =>x.ImageUrl).ToList(),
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