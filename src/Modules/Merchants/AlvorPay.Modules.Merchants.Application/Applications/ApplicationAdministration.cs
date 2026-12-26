using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;
using ApplicationEntity = AlvorPay.Modules.Merchants.Domain.Application;

namespace AlvorPay.Modules.Merchants.Application.Applications;

/// <summary>Changes to an existing application. Each one is audited.</summary>
public sealed class ApplicationAdministration(IMerchantStore store, TimeProvider timeProvider)
{
    /// <param name="applicationId">The application to change.</param>
    /// <param name="name">Its new name.</param>
    /// <param name="description">What it is for, if anyone needs to know.</param>
    /// <param name="paymentMethods">The methods it may use. Empty allows all of the merchant's methods.</param>
    /// <param name="actor">Who changes it.</param>
    /// <param name="cancellationToken">Cancels the change.</param>
    public async Task<Result> UpdateAsync(
        Guid applicationId,
        string name,
        string? description,
        IReadOnlyList<string> paymentMethods,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name)
            || name.Length > ApplicationEntity.MaxNameLength
            || description?.Length > ApplicationEntity.MaxDescriptionLength)
        {
            return Result.Failure(MerchantErrors.InvalidApplication);
        }

        if (paymentMethods.Except(PaymentMethods.All).Any())
        {
            return Result.Failure(MerchantErrors.UnknownPaymentMethod);
        }

        ApplicationEntity? application = await store.FindApplicationAsync(applicationId, cancellationToken);
        if (application is null)
        {
            return Result.Failure(MerchantErrors.ApplicationNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        application.Update(name, description, paymentMethods, now);
        return await SaveAsync(application, "application.changed", actor, now, cancellationToken);
    }

    /// <summary>Turns an application off or on. Its keys stop working at once while it is off.</summary>
    public async Task<Result> SetActiveAsync(
        Guid applicationId,
        bool isActive,
        Actor actor,
        CancellationToken cancellationToken)
    {
        ApplicationEntity? application = await store.FindApplicationAsync(applicationId, cancellationToken);
        if (application is null)
        {
            return Result.Failure(MerchantErrors.ApplicationNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        return application.SetActive(isActive, now)
            ? await SaveAsync(
                application, isActive ? "application.activated" : "application.deactivated", actor, now, cancellationToken)
            : Result.Success();
    }

    private Task<Result> SaveAsync(
        ApplicationEntity application,
        string action,
        Actor actor,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        store.Outbox.Record(actor, action, "application", application.Id, application.MerchantId, now);
        return store.SaveAsync(cancellationToken);
    }
}
