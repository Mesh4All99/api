using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.AuthController;

public record LoginDto
{
    [Required(ErrorMessage = "عفواً, هذا الحلق لا يمكن ان يكون فارغاً.")]
    [EmailAddress]
    public string Email { get; set; } = null!;
    [Required(ErrorMessage = "عفواً, هذا الحلق لا يمكن ان يكون فارغاً.")]
    public string Password { get; set; } = null!;
}