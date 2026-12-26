using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Identity.Infrastructure.Email;

/// <summary>Sends one due link: save the hash of a new token, send the token, save that it was sent.</summary>
public sealed class EmailLinkProcessor(
    IServiceScopeFactory scopeFactory,
    IEmailSender sender,
    IdentityOptions options,
    TimeProvider timeProvider)
{
    /// <returns>False when no email is due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Send a due email");
        IIdentityStore store = scope.ServiceProvider.GetRequiredService<IIdentityStore>();
        EmailLink? link = await store.LockDueLinkAsync(timeProvider.GetUtcNow(), cancellationToken);
        if (link is null)
        {
            return false;
        }

        User? user = await store.FindUserAsync(link.UserId, cancellationToken);
        string token = SecureToken.Generate();
        bool canSend = link.BeginSending(SecureToken.Hash(token), timeProvider.GetUtcNow());
        Result saved = await store.SaveAsync(cancellationToken);
        if (!saved.IsSuccess || !canSend || user is not { IsActive: true })
        {
            return true;
        }

        string portalUrl = user.StaffRole is not null && options.AdminPortalUrl.Length > 0
            ? options.AdminPortalUrl
            : options.PortalUrl;
        (string subject, string body) = EmailTexts.For(link.Purpose, portalUrl, token);
        await sender.SendAsync(user.Email, subject, body, cancellationToken);
        link.MarkSent(timeProvider.GetUtcNow());

        // If the person already used the link, this save loses to theirs, which is right.
        await store.SaveAsync(CancellationToken.None);
        return true;
    }
}
