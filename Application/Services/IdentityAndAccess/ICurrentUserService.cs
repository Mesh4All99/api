
namespace Application_Layer.Services.IdentityAndAccess;

public interface ICurrentUserService
{
    Task<User?> GetUserAsync();
    string? GetUserId();
    bool IsAuthenticatedAsync();
}
