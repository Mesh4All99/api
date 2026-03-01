using Application_Layer.Models.SendDTO;
using Application_Layer.Models.SendDTO.CategoryController;
using Application_Layer.Models.SendDTO.PlaceController;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application_Layer.Models;

public class AuthenticationResult
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public TokenDTO? Token { get; set; }
    public IdentityResult? IdentityResult { get; set; }
}

public class CategoryResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = null!;
    public SendCategoriesDto ? Category { get; set; }
}