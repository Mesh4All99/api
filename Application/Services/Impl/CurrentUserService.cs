using System.Security.Claims;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Application_Layer.Services.Impl;

public class CurrentUserService(IHttpContextAccessor contextAccessor, UserManager<User> userManager)
    : ICurrentUserService
{
    public async Task<User?> GetUserAsync()
    {
        var claimsPrincipal = contextAccessor.HttpContext?.User;

        if (claimsPrincipal == null)
            return null;

        return await userManager.GetUserAsync(claimsPrincipal);
    }

    public string? GetUserId()
    {
        return contextAccessor.HttpContext?
            .User?
            .FindFirst(ClaimTypes.NameIdentifier)?
            .Value;
    }

    public bool IsAuthenticatedAsync()
    {
        var claimPrincipals =contextAccessor.HttpContext;
        if (claimPrincipals == null) return false;
        var user = claimPrincipals.User;
        return user.Identity!.IsAuthenticated;
    }
}