using System.Security.Cryptography;
using System.Text.Json;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application.Creation;

/// <summary>
/// Creates something at most once for each idempotency key. What was created, the key and the answer are
/// saved in one transaction, so none can exist without the others (ADR-007).
/// </summary>
internal static class IdempotentWork
{
    /// <param name="store">Saves the work.</param>
    /// <param name="scope">Whose key it is, and for which operation.</param>
    /// <param name="request">The fields that define the request. The same key needs the same fields.</param>
    /// <param name="lifetime">How long the key is remembered.</param>
    /// <param name="now">The current time.</param>
    /// <param name="create">Checks the request and adds what it creates to the store, without saving.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    public static async Task<Result<IdempotentAnswer<TView>>> RunAsync<TView>(
        IPaymentStore store,
        IdempotencyScope scope,
        object request,
        TimeSpan lifetime,
        DateTimeOffset now,
        Func<Task<Result<TView>>> create,
        CancellationToken cancellationToken)
    {
        byte[] requestHash = SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(request));
        KeyReservation reservation = await store.ReserveKeyAsync(
            scope.ApplicationId, scope.Operation, scope.Key, now, cancellationToken);
        if (reservation.IsBusy)
        {
            return Result.Failure<IdempotentAnswer<TView>>(PaymentErrors.KeyInProgress);
        }

        // Checked before anything else, so a retry learns what happened even if the rules changed since.
        if (reservation.Existing is { } existing)
        {
            return CryptographicOperations.FixedTimeEquals(existing.RequestHash, requestHash)
                ? Result.Success(new IdempotentAnswer<TView>(
                    JsonSerializer.Deserialize<TView>(existing.Response)!, IsReplay: true))
                : Result.Failure<IdempotentAnswer<TView>>(PaymentErrors.KeyReused);
        }

        Result<TView> created = await create();
        if (!created.IsSuccess)
        {
            return Result.Failure<IdempotentAnswer<TView>>(created.Error);
        }

        store.Add(new IdempotencyRecord
        {
            ApplicationId = scope.ApplicationId,
            Operation = scope.Operation,
            Key = scope.Key,
            MerchantId = scope.MerchantId,
            RequestHash = requestHash,
            Response = JsonSerializer.Serialize(created.Value),
            CreatedAt = now,
            ExpiresAt = now + lifetime,
        });
        SaveOutcome saved = await store.SaveAsync(cancellationToken);
        return saved switch
        {
            SaveOutcome.Saved => Result.Success(new IdempotentAnswer<TView>(created.Value, IsReplay: false)),
            SaveOutcome.ChangedByAnother => Result.Failure<IdempotentAnswer<TView>>(PaymentErrors.ConcurrentChange),
            _ => throw new InvalidOperationException($"{scope.Operation} could not be saved: {saved}."),
        };
    }

    /// <summary>PostgreSQL stores microseconds. Rounding first keeps the answer equal to what is read later.</summary>
    public static DateTimeOffset GetStorableTime(this TimeProvider timeProvider)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        return now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMicrosecond));
    }
}
