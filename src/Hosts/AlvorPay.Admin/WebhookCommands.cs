using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Webhooks.Application.Administration;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Admin;

internal static class WebhookCommands
{
    public const string Usage =
        """
          register-webhook <application ID> <URL> [<event>...]
                                                        Create a webhook and show its secret once. Without events
                                                        it receives the four final results of a payment
          remove-webhook <webhook ID>                   Stop sending to it
          rotate-webhook-secret <webhook ID>            Add a second secret and show it once
          revoke-webhook-secret <webhook ID> <secret ID>
          list-dead-webhooks                            Show the latest 100 deliveries that were given up
          resend-webhook <delivery ID>                  Try a given-up delivery again
          generate-encryption-key                       Print a new key for Webhooks:EncryptionKeys
        """;

    /// <returns>Null when the arguments are not a webhook command.</returns>
    public static async Task<Result<string>?> RunAsync(
        IReadOnlyList<string> args,
        IServiceProvider services,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (args is ["generate-encryption-key"])
        {
            return Result.Success(AesSecretProtector.GenerateKey());
        }

        WebhookAdministration administration = services.GetRequiredService<WebhookAdministration>();
        return args switch
        {
            ["register-webhook", var id, var url, ..] when Guid.TryParse(id, out Guid applicationId) =>
                Show(await administration.RegisterAsync(
                    applicationId, url, args.Count > 3 ? [.. args.Skip(3)] : null, actor, cancellationToken)),
            ["remove-webhook", var id] when Guid.TryParse(id, out Guid endpointId) =>
                AdminCommands.Done(await administration.RemoveAsync(endpointId, actor, cancellationToken)),
            ["rotate-webhook-secret", var id] when Guid.TryParse(id, out Guid endpointId) =>
                Show(await administration.RotateSecretAsync(endpointId, actor, cancellationToken)),
            ["revoke-webhook-secret", var id, var secret] when Guid.TryParse(id, out Guid endpointId)
                && Guid.TryParse(secret, out Guid secretId) =>
                AdminCommands.Done(
                    await administration.RevokeSecretAsync(endpointId, secretId, actor, cancellationToken)),
            ["resend-webhook", var id] when Guid.TryParse(id, out Guid deliveryId) =>
                AdminCommands.Done(await administration.SendAgainAsync(deliveryId, actor, cancellationToken)),
            ["list-dead-webhooks"] => await ListDeadAsync(services, cancellationToken),
            _ => null,
        };
    }

    private static Result<string> Show(Result<NewSecret> result) => result.IsSuccess
        ? Result.Success(
            $"""
            Webhook ID: {result.Value.EndpointId}
            Secret ID:  {result.Value.SecretId}
            Secret:     {result.Value.Secret}
            Store the secret now. It cannot be shown again.
            """)
        : Result.Failure<string>(result.Error);

    private static async Task<Result<string>> ListDeadAsync(
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        List<WebhookDelivery> dead = await services.GetRequiredService<WebhooksDbContext>().Deliveries
            .AsNoTracking()
            .Include(delivery => delivery.Attempts)
            .Where(delivery => delivery.Status == DeliveryStatus.Dead)
            .OrderByDescending(delivery => delivery.FinishedAt)
            .Take(100)
            .ToListAsync(cancellationToken);
        return Result.Success(dead.Count == 0
            ? "No webhook has been given up."
            : string.Join(Environment.NewLine, dead.Select(Describe)));
    }

    private static string Describe(WebhookDelivery delivery)
    {
        WebhookAttempt last = delivery.Attempts.MaxBy(attempt => attempt.StartedAt)!;
        string reason = last.Error ?? last.ResponseStatus?.ToString() ?? "no result was saved";
        return $"{delivery.FinishedAt:u}  delivery {delivery.Id}  webhook {delivery.EndpointId}  "
            + $"{delivery.EventType}: {reason}";
    }
}
