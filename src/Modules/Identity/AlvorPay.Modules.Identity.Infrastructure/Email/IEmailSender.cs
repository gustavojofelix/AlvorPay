namespace AlvorPay.Modules.Identity.Infrastructure.Email;

public interface IEmailSender
{
    Task SendAsync(string address, string subject, string body, CancellationToken cancellationToken);
}
