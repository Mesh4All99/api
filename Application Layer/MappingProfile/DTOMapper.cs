using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Entities;
using Persistence_Layer.Persistence;

namespace Application_Layer.MappingProfile;

public static class DtoMapper
{
    public static PlaceDto MapToPlaceDto(this PlaceDetails model)
    {
        int noRates = model.Place?.Rates.Count ?? 0;
        var rates = model.Place?.Rates.Select(s => s.RateValue);
        
        double total = rates?.Sum(s => (double)s) ?? 0;

        return new PlaceDto()
        {
            Name = model.PlaceName,
            Type = model.Type,
            Address =  model.Address!,
            AverageRating = model.Place!.Rates.Average(r => r.RateValue),
            ImageUrl = model.Images!.Select(x => x.ImageUrl).FirstOrDefault(),
        };
    }
}