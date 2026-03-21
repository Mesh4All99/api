using System.ComponentModel.DataAnnotations;
using Domain_Layer.Enums;

namespace Application_Layer.Models.ReciveDTOs.AuthController;

public record RegisterDto
{
    [Required(ErrorMessage = "عفواً، اسم المستخدم مطلوب")]
    public string Username { get; set; } = null!;
    [EmailAddress(ErrorMessage = "عفواً، البريد الألكتروني مطلوب")]
    public string Email { get; set; } = null!;
    [Required(ErrorMessage = "يرجى ادخال كلمة المرور، هذا الحقل لا يمكن ان يكون فارغاً.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare("Password", ErrorMessage = "حقل كلمة المرور و حقل تأكيد كلمة المرور لايتطابقان يرجى ادخال نفس كلمة المرور.")]
    public string ConfirmPassword { get; set; } = null!;
    public UserType UserType { get; set; }
    [Required(ErrorMessage = "لا يمكن ان يكون توكن جهاز الاندرويد فارغاً.")]
    public string DeviceToken { get; set; } = null!;
}