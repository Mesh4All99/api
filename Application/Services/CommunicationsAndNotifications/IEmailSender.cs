
namespace Application_Layer.Services;

public interface IEmailSender
{
    Task SendConfirmationEmailAsync(User user, string baseUrl);
    Task SendForgotPasswordEmailAsync(User user, string baseUrl);
    Task DeactivateAccountAsync(User user, string baseUrl);
    Task ReactivateAccountAsync(User user, string urlProvider);
}
