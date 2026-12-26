using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using AlvorPay.Modules.Identity.Infrastructure.Email;

namespace AlvorPay.IntegrationTests.Platform;

/// <summary>Keeps emails instead of sending them.</summary>
public sealed partial class Mailbox : IEmailSender
{
    private readonly ConcurrentQueue<(string Address, string Body)> _emails = [];

    public int CountFor(string address) => _emails.Count(email => email.Address == address);

    /// <summary>The token in the latest email to an address.</summary>
    public string GetToken(string address) =>
        Token().Match(GetBody(address)).Groups[1].Value;

    /// <summary>The latest email to an address.</summary>
    public string GetBody(string address) => _emails.Last(email => email.Address == address).Body;

    public Task SendAsync(string address, string subject, string body, CancellationToken cancellationToken)
    {
        _emails.Enqueue((address, body));
        return Task.CompletedTask;
    }

    [GeneratedRegex(@"\?token=(\S+)")]
    private static partial Regex Token();
}
