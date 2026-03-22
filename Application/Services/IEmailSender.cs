using Domain_Layer.Entities;

namespace Application_Layer.Services;

public interface IEmailSender
{
    Task SendConfirmationEmailAsync(User user, string urlProvider);
    Task SendForgotPasswordEmailAsync(User user, string urlProvider);
    Task DeactivateAccountAsync(User user, string urlProvider);
    Task ReactivateAccountAsync(User user, string urlProvider);
}