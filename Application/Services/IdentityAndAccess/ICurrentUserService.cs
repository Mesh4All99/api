
namespace Application_Layer.Services;

public interface ICurrentUserService
{
    Task<User?> GetUserAsync();
    string? GetUserId();
    bool IsAuthenticatedAsync();
}
