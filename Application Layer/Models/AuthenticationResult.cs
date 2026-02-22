using Application_Layer.Models.SendDTO;
using Microsoft.AspNetCore.Identity;

namespace Application_Layer.Models;

public class AuthenticationResult
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public TokenDTO? Token { get; set; }
    public IdentityResult? IdentityResult { get; set; }
}