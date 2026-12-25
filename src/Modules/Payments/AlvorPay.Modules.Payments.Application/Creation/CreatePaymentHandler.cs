using System.Security.Cryptography;
using System.Text.Json;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Creation;

/// <summary>
/// Records a payment and returns at once; a worker submits it afterwards. The payment and its idempotency
/// key are saved in one transaction, so one cannot exist without the other.
/// </summary>
public sealed class CreatePaymentHandler(
    IPaymentStore store,
    IPaymentProviders providers,
    IMerchantPaymentMethods merchantMethods,
    PaymentOptions options,
    TimeProvider timeProvider)
{
    private const string Operation = "payments.create";

    public async Task<Result<CreatedPayment>> HandleAsync(CreatePayment request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        // PostgreSQL stores microseconds. Rounding first keeps this answer equal to what is read later.
        DateTimeOffset now = timeProvider.GetUtcNow();
        now = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMicrosecond));
        byte[] requestHash = Hash(request);
        KeyReservation reservation = await store.ReserveKeyAsync(
            request.ApplicationId, Operation, request.IdempotencyKey, now, cancellationToken);
        if (reservation.IsBusy)
        {
            return Result.Failure<CreatedPayment>(PaymentErrors.KeyInProgress);
        }

        // Checked before anything else, so a retry learns about its payment even if the merchant was
        // suspended or the method disabled in the meantime.
        if (reservation.Existing is { } existing)
        {
            return CryptographicOperations.FixedTimeEquals(existing.RequestHash, requestHash)
                ? Result.Success(new CreatedPayment(
                    JsonSerializer.Deserialize<PaymentView>(existing.Response)!, IsReplay: true))
                : Result.Failure<CreatedPayment>(PaymentErrors.KeyReused);
        }

        if (!request.CanStartPayments)
        {
            return Result.Failure<CreatedPayment>(PaymentErrors.MerchantSuspended);
        }

        string method = request.Method.ToString().ToUpperInvariant();
        ProviderDescription? provider = providers.FindForMethod(method);
        if (provider is null)
        {
            return Result.Failure<CreatedPayment>(PaymentErrors.MethodNotAvailable);
        }

        if (!await merchantMethods.IsEnabledAsync(request.MerchantId, method, cancellationToken))
        {
            return Result.Failure<CreatedPayment>(PaymentErrors.MethodNotEnabled);
        }

        Payment payment = Payment.Create(
            request.MerchantId,
            request.ApplicationId,
            request.MerchantReference,
            request.Amount,
            request.Method,
            request.CustomerPhoneNumber,
            provider.Code,
            options.TimeToSubmit,
            request.TraceId,
            now);
        PaymentView view = PaymentView.From(payment);
        store.Add(payment);
        store.Add(new IdempotencyRecord
        {
            ApplicationId = request.ApplicationId,
            Operation = Operation,
            Key = request.IdempotencyKey,
            MerchantId = request.MerchantId,
            RequestHash = requestHash,
            Response = JsonSerializer.Serialize(view),
            CreatedAt = now,
            ExpiresAt = now + options.IdempotencyKeyLifetime,
        });
        SaveOutcome saved = await store.SaveAsync(cancellationToken);
        return saved == SaveOutcome.Saved
            ? Result.Success(new CreatedPayment(view, IsReplay: false))
            : throw new InvalidOperationException($"A new payment could not be saved: {saved}.");
    }

    /// <summary>Hashes the fields that define the payment, so formatting differences do not matter.</summary>
    private static byte[] Hash(CreatePayment request) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
        new
        {
            request.MerchantReference,
            request.Amount.MinorUnits,
            Currency = request.Amount.Currency.Code,
            Method = request.Method.ToString(),
            request.CustomerPhoneNumber,
        }));
}
