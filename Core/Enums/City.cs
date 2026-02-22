using System.ComponentModel.DataAnnotations;

namespace Domain_Layer.Enums;

public enum City
{
    Mukalla,
    Seiyun,
    [Display(Name = "Al-Shihr")]
    AlShihr,
    Tarim,
    Shibam,
    [Display(Name = "Al-Qatn")]
    AlQatn,
    [Display(Name = "Daw'an")]
    Dawan,
    Sah,
    [Display(Name = "Al-Abr")]
    AlAbr,
    Thamud,
    Hura,
    [Display(Name = "Wadi Al-Ayn")]
    Wadi_Al_Ayn,
    Rakhyah,
    Rumah,
    [Display(Name = "Al-Qaf")]
    AlQaf,
    [Display(Name = "Zamakh wa Manwakh")]
    Zamakh_wa_Manwakh,
    [Display(Name = "Hajar Al-Say'ar")]
    Hajar_Al_Say_ar,
    [Display(Name = "Ghail Ba Wazir")]
    Ghail_Ba_Wazir,
    [Display(Name = "Brom Mayfa")]
    Brom_Mayfa,
    [Display(Name = "The Eastern Dis")]
    The_Eastern_Dis,
    [Display(Name = "Ar-Raydah wa Qusayar")]
    Ar_Raydah_wa_Qusayar,
    Hajr,
    Yabuth,
    [Display(Name = "Ghail Bin Yameen")]
    Ghail_Bin_Yameen,
}