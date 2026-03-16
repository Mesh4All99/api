using Domain_Layer.Entities;

namespace Application_Layer.Services;

public interface IEmailSender
{
    Task SendConfirmationEmailAsync(User user);
    Task SendForgotPasswordEmailAsync(User user);
    Task DeactivateAccountAsync(User user);
    Task ReactivateAccountAsync(User user);
}