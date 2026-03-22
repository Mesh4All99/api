using Application_Layer.Common.Email;
using Application_Layer.Helper;
using Application_Layer.Templates;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using N_Tier.Application.Services;

namespace Application_Layer.Services.Impl;

public class EmailSender(UserManager<User> userManager,ITemplateService templateService, IEmailService emailService) : IEmailSender
{
    public async Task SendConfirmationEmailAsync(User user, string urlProvider)
    {
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var param = new Dictionary<string, string?>
        {
            { "token", token },
            { "email", user.Email },
        };
        var url = Path.Combine(urlProvider,Routing.Authentication.EmailVerified);
        var encodedToken = QueryHelpers.AddQueryString(url, param);
        
        var emailBody = templateService.ReplaceInTemplate(await templateService.GetTemplateAsync(TemplateConstants.ConfirmEmail),new Dictionary<string, string> { { "{UserUserName}", user.UserName! }, { "{Token}",encodedToken } });
        await emailService.SendEmailAsync(EmailMessage.Create(user.Email!,emailBody,"طلب تأكيد البريد الإلكتروني الخاصة بك"));

    }
    public async Task SendForgotPasswordEmailAsync(User user,string urlProvider)
    {
        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var param = new Dictionary<string, string?>
        {
            { "token", token },
            { "email", user.Email },
        };
        var url = Path.Combine(urlProvider,Routing.Authentication.ResetPassword);
        var callback = QueryHelpers.AddQueryString(url, param);
        
        var emailBody = templateService.ReplaceInTemplate(await templateService.GetTemplateAsync(TemplateConstants.ForgetEmailTemp),new Dictionary<string, string> { { "{UserUserName}", user.UserName! }, { "{Token}",callback } });
        await emailService.SendEmailAsync(EmailMessage.Create(user.Email!,emailBody,"طلب إعادة تعيين كلمة المرور الخاصة بك"));
    }

    public async Task DeactivateAccountAsync(User user,string urlProvider)
    {
        var param = new Dictionary<string, string?>
        {
            { "email", user.Email! },
        };
        var url = Path.Combine(urlProvider,"UserSettings/Reactivate");
        var callback = QueryHelpers.AddQueryString(url, param);
        
        var emailBody = templateService.ReplaceInTemplate(await templateService.GetTemplateAsync(TemplateConstants.DeactivateAccount),new Dictionary<string, string> {{ "{ReactivateLink}",callback },{ "{UserUserName}", user.UserName! }});
        await emailService.SendEmailAsync(EmailMessage.Create(user.Email!,emailBody,"سنفتقد وجودك معنا.. تم تعطيل حسابك مؤقتاً طبيق نقطة وصل."));
    }

    public async Task ReactivateAccountAsync(User user,string urlProvider)
    {
        var url = $"{urlProvider}/Login";
        var emailBody = templateService.ReplaceInTemplate(await templateService.GetTemplateAsync(TemplateConstants.ReactivateAccount),new Dictionary<string, string> {{ "{UserUserName}", user.UserName! },{"{AppDashboardLink}",url}});
        await emailService.SendEmailAsync(EmailMessage.Create(user.Email!,emailBody,"سنفتقد وجودك معنا.. تم تعطيل حسابك مؤقتاً طبيق نقطة وصل."));
    }
}