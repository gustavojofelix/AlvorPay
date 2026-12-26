using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Application.Merchants;

/// <summary>The details, verification and limits of a merchant. Each change is audited.</summary>
public sealed class MerchantAdministration(IMerchantStore store, TimeProvider timeProvider)
{
    public Task<Result> UpdateAsync(
        Guid merchantId,
        string name,
        MerchantProfile profile,
        Actor actor,
        CancellationToken cancellationToken) =>
        MerchantDetailsValidator.Instance.Check(new MerchantDetails(name, profile)) is { } invalid
            ? Task.FromResult(Result.Failure(invalid))
            : ChangeAsync(
                merchantId,
                (merchant, now) => merchant.UpdateDetails(name, profile, now),
                "merchant.details-changed",
                actor,
                details: null,
                cancellationToken);

    public Task<Result> RequestVerificationAsync(
        Guid merchantId,
        Actor actor,
        CancellationToken cancellationToken) => ChangeAsync(
            merchantId,
            (merchant, now) => merchant.RequestVerification(now),
            "merchant.verification-requested",
            actor,
            details: null,
            cancellationToken);

    /// <param name="merchantId">The merchant that asked.</param>
    /// <param name="isAccepted">False to send the details back for correction.</param>
    /// <param name="note">Shown to the merchant. Required when the details are sent back.</param>
    /// <param name="actor">The staff member who checked the details.</param>
    /// <param name="cancellationToken">Cancels the change.</param>
    public Task<Result> DecideVerificationAsync(
        Guid merchantId,
        bool isAccepted,
        string? note,
        Actor actor,
        CancellationToken cancellationToken) => ChangeAsync(
            merchantId,
            (merchant, now) => merchant.DecideVerification(isAccepted, note, now),
            isAccepted ? "merchant.verified" : "merchant.verification-rejected",
            actor,
            details: null,
            cancellationToken);

    public Task<Result> ChangeLimitsAsync(
        Guid merchantId,
        PaymentLimits limits,
        Actor actor,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(limits);
        return ChangeAsync(
            merchantId,
            (merchant, now) => merchant.ChangeLimits(limits, now),
            "merchant.limits-changed",
            actor,
            new Dictionary<string, string>
            {
                ["minAmount"] = Describe(limits.MinAmount),
                ["maxAmount"] = Describe(limits.MaxAmount),
                ["dailyAmount"] = Describe(limits.DailyAmount),
            },
            cancellationToken);
    }

    private static string Describe(long? minorUnits) =>
        minorUnits?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "none";

    private async Task<Result> ChangeAsync(
        Guid merchantId,
        Func<Merchant, DateTimeOffset, Result> change,
        string action,
        Actor actor,
        IReadOnlyDictionary<string, string>? details,
        CancellationToken cancellationToken)
    {
        Merchant? merchant = await store.FindMerchantAsync(merchantId, cancellationToken);
        if (merchant is null)
        {
            return Result.Failure(MerchantErrors.MerchantNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result changed = change(merchant, now);
        if (!changed.IsSuccess)
        {
            return changed;
        }

        store.Outbox.Record(actor, action, "merchant", merchant.Id, merchant.Id, now, details);
        return await store.SaveAsync(cancellationToken);
    }
}
