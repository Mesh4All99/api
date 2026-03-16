using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.UsersettingsController;

public record ChangePasswordDto
{
    [Required(ErrorMessage = "لتغير كلمة المرور يجب إدخال كلمة المرور القديمة اولاً.")]
    [DataType(DataType.Password)]
    public string OldPassword { get; set; } = null!;

    [Required(ErrorMessage = "الرجاء إدخال كلمة السر الجديدة")]
    [DataType(DataType.Password)]
    [MinLength(6,ErrorMessage = "كلمة السر الجديدة لا يمكن ان تكون اقل من 6 خانات.")]
    public string NewPassword { get; set; } = null!;

}