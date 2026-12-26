using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Merchants.Domain;

/// <summary>A business that collects payments through AlvorPay.</summary>
public sealed class Merchant : IMerchantOwned
{
    public const int MaxNameLength = 200;
    public const int MaxNoteLength = 1000;

    private Merchant(Guid id, string name, MerchantStatus status, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        Id = id;
        Name = name;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; }

    public string Name { get; private set; }

    public MerchantStatus Status { get; private set; }

    /// <summary>Methods the merchant may use for new payments. None until staff enable them.</summary>
    public IReadOnlyList<string> PaymentMethods { get; private set; } = [];

    public MerchantProfile Profile { get; private set; } = new();

    public VerificationStatus Verification { get; private set; }

    /// <summary>What Alvor told the merchant about the last decision.</summary>
    public string? VerificationNote { get; private set; }

    public PaymentLimits Limits { get; private set; } = new();

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset UpdatedAt { get; private set; }

    Guid IMerchantOwned.MerchantId => Id;

    public static Merchant Register(string name, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return new Merchant(Guid.CreateVersion7(now), name.Trim(), MerchantStatus.Active, now, now);
    }

    /// <returns>False when the merchant already had this status.</returns>
    public bool ChangeStatus(MerchantStatus status, DateTimeOffset now)
    {
        if (Status == status)
        {
            return false;
        }

        Status = status;
        UpdatedAt = now;
        return true;
    }

    /// <summary>
    /// Changes the details. The legal name and tax number are fixed once Alvor is checking or has checked
    /// them, because they say who receives the money.
    /// </summary>
    public Result UpdateDetails(string name, MerchantProfile profile, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(profile);
        if (Verification is VerificationStatus.Submitted or VerificationStatus.Verified
            && (profile.LegalName != Profile.LegalName || profile.TaxNumber != Profile.TaxNumber))
        {
            return Result.Failure(MerchantErrors.VerifiedDetailsLocked);
        }

        Name = name.Trim();
        Profile = profile;
        UpdatedAt = now;
        return Result.Success();
    }

    public Result RequestVerification(DateTimeOffset now)
    {
        if (Verification is VerificationStatus.Submitted or VerificationStatus.Verified)
        {
            return Result.Failure(MerchantErrors.VerificationAlreadyRequested);
        }

        if (!Profile.IsComplete)
        {
            return Result.Failure(MerchantErrors.ProfileIncomplete);
        }

        Verification = VerificationStatus.Submitted;
        VerificationNote = null;
        UpdatedAt = now;
        return Result.Success();
    }

    public Result DecideVerification(bool isAccepted, string? note, DateTimeOffset now)
    {
        if (Verification != VerificationStatus.Submitted)
        {
            return Result.Failure(MerchantErrors.VerificationNotRequested);
        }

        if (note?.Length > MaxNoteLength || (!isAccepted && string.IsNullOrWhiteSpace(note)))
        {
            return Result.Failure(MerchantErrors.InvalidNote);
        }

        Verification = isAccepted ? VerificationStatus.Verified : VerificationStatus.Rejected;
        VerificationNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        UpdatedAt = now;
        return Result.Success();
    }

    public Result ChangeLimits(PaymentLimits limits, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(limits);
        if (!limits.IsValid)
        {
            return Result.Failure(MerchantErrors.InvalidLimits);
        }

        Limits = limits;
        UpdatedAt = now;
        return Result.Success();
    }

    /// <returns>False when nothing changed.</returns>
    public bool ChangePaymentMethod(string method, bool isEnabled, DateTimeOffset now)
    {
        if (!Domain.PaymentMethods.All.Contains(method))
        {
            throw new ArgumentException("Unknown payment method.", nameof(method));
        }

        if (PaymentMethods.Contains(method) == isEnabled)
        {
            return false;
        }

        PaymentMethods = isEnabled
            ? [.. PaymentMethods, method]
            : [.. PaymentMethods.Where(enabled => enabled != method)];
        UpdatedAt = now;
        return true;
    }
}
