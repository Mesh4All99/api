using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.AuthController;

public record PasswordResetDto
{
    [Required(ErrorMessage = "الرجاء ادخال كلمة السر الجديدة")]
    [DataType(DataType.Password)]
    public string? Password { get; set; } = null!;
    
    [Required(ErrorMessage = "الرجاء ادخل تأكيد كلمة السر الجديدة")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "كلمة المرور وتأكيد كلمة المرور لا يتطابقان.")]
    // تستخدم للمطابقة فقط
    public string? ConfirmPassword { get; set; } = null!;

    [Required(ErrorMessage = "البريد الالكتروني مطلوب")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "التوكين مطلوبة")]
    public string Token { get; set; } = null!;
}