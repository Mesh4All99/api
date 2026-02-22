using System.ComponentModel.DataAnnotations;

namespace Domain_Layer.Enums;

public enum PlaceType
{
    [Display(Name = "Food & Drink")]
    FoodAndDrink,
    [Display(Name = "Lodging & Hospitality")]
    LodgingAndHospitality,
    [Display(Name = "Medical & Health")]
    MedicalAndHealth,
    [Display(Name = "Retail & Shopping")]
    RetailAndShopping,
    Services,
    [Display(Name = "Entertainment & Arts")]
    EntertainmentAndArts,
    Education,
    [Display(Name = "Transport & Travel")]
    TransportAndTravel,
    [Display(Name = "Public & Civic")]
    PublicAndCivic,
    [Display(Name = "Religious & Spiritual")]
    ReligiousAndSpiritual,
    [Display(Name = "Outdoors & Recreation")]
    OutdoorsAndRecreation,
    [Display(Name = "Corporate & Industrial")]
    CorporateAndIndustrial,
    Other
}