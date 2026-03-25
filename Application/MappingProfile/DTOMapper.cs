using Application_Layer.Models.SendDTO.RateController;
using Domain_Layer.Entities;

namespace Application_Layer.MappingProfile;

public static class DtoMapper
{
    public static RateResponse MapToRateResponse(this Review model)
    {
        return new RateResponse
        {
            RateId =  model.ReviewId,
            PlaceId = model.PlaceId,
            RateValue =  model.RateValue,
            Note =  model.Note,
            PlaceName = model.Place.PlaceName,
            CreatedAt = model.CreatedAt.ToString("O"),
        };
    }
}