using Microsoft.AspNetCore.Http;

namespace Application_Layer.Services.Impl;

public class UrlProvider(IHttpContextAccessor httpContextAccessor) : IUrlProvider
{
    public string GetBaseUrl()
    {
        var request = httpContextAccessor.HttpContext?.Request;
    
        return request != null 
            ? $"{request.Scheme}://{request.Host}{request.PathBase}" 
            : "/"; 
    }
}