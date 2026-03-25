using Application_Layer.Models.SendDTO.ReviewController;
using Domain_Layer.Entities;

namespace Application_Layer.MappingProfile;

public static class DtoMapper
{
    public static ReviewResponse MapToRateResponse(this Review model)
    {
        return new ReviewResponse
        {
            ReviewId =  model.ReviewId,
            PlaceId = model.PlaceId,
            RateValue =  model.RateValue,
            Note =  model.Note,
            PlaceName = model.Place.PlaceName,
            CreatedAt = model.CreatedAt.ToString("O"),
        };
    }
}