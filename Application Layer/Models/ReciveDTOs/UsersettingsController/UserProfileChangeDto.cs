using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Application_Layer.Models.ReciveDTOs.UsersettingsController;

public record UserProfileChangeDto
{
    [MaxLength(20,ErrorMessage = "هذا الحقل لا يمكن ان يكون أطول من 20 خانة.")]
    public string? UserName { get; set; }

    public string? Bio { get; set; } = string.Empty;
}