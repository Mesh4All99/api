using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Domain_Layer.Enums;
public enum City
{
    [JsonStringEnumMemberName("المكلا")]
    Mukalla,

    [JsonStringEnumMemberName("سيئون")]
    Seiyun,

    [JsonStringEnumMemberName("الشحر")]
    AlShihr,

    [JsonStringEnumMemberName("تريم")]
    Tarim,

    [JsonStringEnumMemberName("شبام")]
    Shibam,

    [JsonStringEnumMemberName("القطن")]
    AlQatn,

    [JsonStringEnumMemberName("دوعن")]
    Dawan,

    [JsonStringEnumMemberName("ساه")]
    Sah,

    [JsonStringEnumMemberName("العبر")]
    AlAbr,

    [JsonStringEnumMemberName("ثمود")]
    Thamud,

    [JsonStringEnumMemberName("حورة")]
    Hura,

    [JsonStringEnumMemberName("وادي العين")]
    Wadi_Al_Ayn,

    [JsonStringEnumMemberName("رخية")]
    Rakhyah,

    [JsonStringEnumMemberName("رماه")]
    Rumah,

    [JsonStringEnumMemberName("القف")]
    AlQaf,

    [JsonStringEnumMemberName("زمخ ومنوخ")]
    Zamakh_wa_Manwakh,

    [JsonStringEnumMemberName("حجر الصيعر")]
    Hajar_Al_Say_ar,

    [JsonStringEnumMemberName("غيل باوزير")]
    Ghail_Ba_Wazir,

    [JsonStringEnumMemberName("بروم ميفع")]
    Brom_Mayfa,

    [JsonStringEnumMemberName("الديس الشرقية")]
    The_Eastern_Dis,

    [JsonStringEnumMemberName("الريدة وقصيعر")]
    Ar_Raydah_wa_Qusayar,

    [JsonStringEnumMemberName("حجر")]
    Hajr,

    [JsonStringEnumMemberName("يبعث")]
    Yabuth,

    [JsonStringEnumMemberName("غيل بن يمين")]
    Ghail_Bin_Yameen
}