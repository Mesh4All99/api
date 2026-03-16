using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.AuthController;

public record UpdateUserPasswordDto
{
    [Required(ErrorMessage = "كلمة المرور السابقة مطلوبة")]
    public string OldPassword { get; set; } = null!;
    
    [Required(ErrorMessage = "كلمة المرور الجديدة مطلوبة")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = null!;

    [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "حقل كلمة المرور و حقل تأكيد كلمة المرور لايتطابقان.")]
    public string ConfirmPassword { get; set; } = null!;
}