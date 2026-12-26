using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace AlvorPay.Modules.Identity.Infrastructure.Email;

internal sealed class SmtpEmailSender(IOptions<EmailOptions> options) : IEmailSender
{
    public async Task SendAsync(string address, string subject, string body, CancellationToken cancellationToken)
    {
        EmailOptions settings = options.Value;
        using SmtpClient client = new(settings.Host, settings.Port) { EnableSsl = settings.UseTls };
        if (!string.IsNullOrEmpty(settings.UserName))
        {
            client.Credentials = new NetworkCredential(settings.UserName, settings.Password);
        }

        using MailMessage message = new(settings.From, address, subject, body);
        await client.SendMailAsync(message, cancellationToken);
    }
}
