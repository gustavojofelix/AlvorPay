using Microsoft.AspNetCore.Hosting;

namespace AlvorPay.HostTests;

internal static class IdentitySettings
{
    /// <summary>What the hosts need for sign-in and emails, so that a test can leave out something else.</summary>
    public static IWebHostBuilder UseIdentitySettings(this IWebHostBuilder builder) => builder
        .UseSetting("Identity:ActiveEncryptionKey", "test")
        .UseSetting("Identity:EncryptionKeys:test", Convert.ToBase64String(new byte[32]))
        .UseSetting("Identity:PortalUrl", "https://portal.test")
        .UseSetting("Email:Host", "127.0.0.1")
        .UseSetting("Email:From", "no-reply@alvorpay.test");

    public static IWebHostBuilder UseWebhookSettings(this IWebHostBuilder builder) => builder
        .UseSetting("Webhooks:ActiveEncryptionKey", "test")
        .UseSetting("Webhooks:EncryptionKeys:test", Convert.ToBase64String(new byte[32]));
}
