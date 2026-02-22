using System.ComponentModel.DataAnnotations;

namespace Domain_Layer.Enums;

public enum PlaceType
{
    [Display(Name = "مطاعم وكافيهات")]
    FoodAndDrink,
    [Display(Name = "فنادق وإقامة")]
    LodgingAndHospitality,
    [Display(Name = "خدمات طبية وصحية")]
    MedicalAndHealth,
    [Display(Name = "تسوق وتجزئة")]
    RetailAndShopping,
    [Display(Name = "خدمات عامة")]
    Services,
    [Display(Name = "ترفيه وفنون")]
    EntertainmentAndArts,
    [Display(Name = "تعليم")]
    Education,
    [Display(Name = "نقل وسفر")]
    TransportAndTravel,
    [Display(Name = "مرافق حكومية وعامة")]
    PublicAndCivic,
    [Display(Name = "مساجد ودور عبادة")]
    ReligiousAndSpiritual,
    [Display(Name = "حدائق وأماكن مفتوحة")]
    OutdoorsAndRecreation,
    [Display(Name = "شركات ومؤسسات")]
    CorporateAndIndustrial,
    Other
}