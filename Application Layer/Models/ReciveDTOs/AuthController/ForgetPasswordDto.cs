using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.AuthController;

public record ForgetPasswordDto
{
    [Required(ErrorMessage = "هذا الحقل لا يمكن ان يكون فارغاً.")]
    [EmailAddress(ErrorMessage = "الرجاء إدخال بريد إلكتروني صحيح")]
    public string Email { get; set; } = null!;
}