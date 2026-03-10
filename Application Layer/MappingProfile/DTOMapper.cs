using Application_Layer.Models.ReciveDTOs.CategoryController;
using Application_Layer.Models.SendDTO.CategoryController;
using Application_Layer.Models.SendDTO.PlaceController;
using Application_Layer.Models.SendDTO.RateController;
using Domain_Layer.Entities;

namespace Application_Layer.MappingProfile;

public static class DtoMapper
{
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