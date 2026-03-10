using System.Security.Claims;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Application_Layer.Services.Impl;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly UserManager<User> _userManager;

    public CurrentUserService(IHttpContextAccessor contextAccessor, UserManager<User> userManager)
    {
        _contextAccessor = contextAccessor;
        _userManager = userManager;
    }

    public async Task<User?> GetUserAsync()
    {
        var claimsPrincipal = _contextAccessor.HttpContext?.User;

        if (claimsPrincipal == null)
            return null;

        return await _userManager.GetUserAsync(claimsPrincipal);
    }

    public string? GetUserId()
    {
        return _contextAccessor.HttpContext?
            .User?
            .FindFirst(ClaimTypes.NameIdentifier)?
            .Value;
    }

    public bool? IsAuthenticatedAsync()
    {
        var claimPrincipals =_contextAccessor.HttpContext;
        if (claimPrincipals == null) return null;
        var user = claimPrincipals.User;
        return user.Identity?.IsAuthenticated;
    }
}