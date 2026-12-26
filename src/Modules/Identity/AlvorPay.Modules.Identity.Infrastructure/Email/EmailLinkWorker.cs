using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Identity.Infrastructure.Email;

public sealed class EmailLinkWorker(EmailLinkProcessor processor, ILogger<EmailLinkWorker> logger)
    : PollingWorker(maxConcurrency: 1, TimeSpan.FromSeconds(2), logger)
{
    protected override Task<bool> ProcessNextAsync(CancellationToken cancellationToken) =>
        processor.ProcessNextAsync(cancellationToken);
}
