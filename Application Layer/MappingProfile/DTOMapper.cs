using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.ReciveDTOs.RateController;
using Application_Layer.Models.SendDTO.CategoryController;
using Application_Layer.Models.SendDTO.PlaceController;
using Application_Layer.Models.SendDTO.RateController;
using Domain_Layer.Entities;

namespace Application_Layer.MappingProfile;

public static class DtoMapper
{
    public static MainPage MapToPlaceDto(this Place model)
    {
        return new MainPage
        {
            Id = model.PlaceId,
            Name = model.PlaceName,
            CategoryName = model.SubCategory.Category.CategoryName,
            Address =  model.Address!,
            AverageRating = model.Rates.Any() ? model.Rates.Average(r => r.RateValue).ToString("F1") : "0.0",
            ImageUrl = model.Images!.Any() ? model.Images!.Select(x => x.ImageUrl).FirstOrDefault(): "",
            TotalReviews = model.Rates.Count
        };
    }

    public static CategoryPageDTO MapToCategoriesPageRequest(this Place model)
    {
        return new CategoryPageDTO
        {
            Id = model.PlaceId,
            Name = model.PlaceName,
            Address = model.Address,
            AverageRating = model.Rates.Any() ? model.Rates.Average(r => r.RateValue) : 0.0,
            ImageUrl = model.Images!.Select(x =>x.ImageUrl).ToList(),
            TotalReviews = model.Rates.Count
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

    public static RateResponse MapToRateResponse(this Rate model)
    {
        return new RateResponse
        {
            RateId =  model.RateId,
            PlaceId = model.PlaceId,
            RateValue =  model.RateValue,
            Note =  model.Note,
            PlaceName = model.Place.PlaceName,
            CreatedAt = model.CreatedAt.ToString("O"),
        };
    }
}