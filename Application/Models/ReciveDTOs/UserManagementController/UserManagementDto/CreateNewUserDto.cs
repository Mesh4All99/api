using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto
{
    public class CreateNewUserDto
    {
        [Required(ErrorMessage = "اسم المستخدم مطلوب")]
        [MaxLength(50, ErrorMessage = "اسم المستخدم لا يمكن أن يتجاوز 50 حرفاً")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        [MaxLength(100, ErrorMessage = "البريد الإلكتروني لا يمكن أن يتجاوز 100 حرفاً")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        [MaxLength(20, ErrorMessage = "رقم الهاتف لا يمكن أن يتجاوز 20 حرفاً")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [DataType(DataType.Password)]
        [MaxLength(100, ErrorMessage = "كلمة المرور لا يمكن أن تتجاوز 100 حرفاً")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "كلمة المرور وتأكيد كلمة المرور لا يتطابقان")]
        public string ConfirmPassword { get; set; } = null!;

        public UserType UserType { get; set; }
    }
}
