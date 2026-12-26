using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Checkout;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

/// <summary>
/// What a customer's browser can do without a key. The session ID decides the merchant, and everything after
/// that lookup is limited to it. The request's own scope is not used, because nobody has signed in.
/// </summary>
public sealed class PublicCheckout(
    IServiceScopeFactory scopeFactory,
    IMerchantDirectory merchants,
    TimeProvider timeProvider)
{
    /// <summary>A result can take hours, so the page works for some time after the session has expired.</summary>
    private static readonly TimeSpan ReadableAfterExpiry = TimeSpan.FromDays(7);

    /// <returns>Null when there is no such session, or it ended long ago.</returns>
    public async Task<PublicCheckoutResponse?> ReadAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        CheckoutSession? session = await FindAsync(sessionId, cancellationToken);
        if (session is null)
        {
            return null;
        }

        await using AsyncServiceScope scope = OpenScope(session);
        PaymentsDbContext context = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
        Payment? latest = await context.Payments.AsNoTracking().Where(row => row.CheckoutSessionId == session.Id)
            .OrderByDescending(row => row.Id).FirstOrDefaultAsync(cancellationToken);
        IReadOnlyList<string> methods = await scope.ServiceProvider.GetRequiredService<CheckoutHandler>()
            .GetUsableMethodsAsync(session, cancellationToken);
        IReadOnlyDictionary<Guid, MerchantSummary> names =
            await merchants.FindAsync([session.MerchantId], cancellationToken);

        // A new payment is possible only when no earlier one is under way or has succeeded.
        bool isFree = latest is null || (latest.Status.IsFinal() && latest.Status != PaymentStatus.Succeeded);
        return new PublicCheckoutResponse(
            session.Id,
            names[session.MerchantId].Name,
            session.MerchantReference,
            session.Details.Description,
            new MoneyResponse(session.AmountMinorUnits, session.CurrencyCode),
            methods,
            isFree && methods.Count > 0 && !session.IsExpired(timeProvider.GetUtcNow()),
            session.Details.ReturnUrl,
            session.Details.CancelUrl,
            session.ExpiresAt,
            latest is null
                ? null
                : new PublicPaymentResponse(
                    latest.Id,
                    latest.Method.ToText(),
                    latest.Status.ToText(),
                    latest.FailureReason,
                    latest.UpdatedAt));
    }

    public async Task<Result> PayAsync(
        Guid sessionId,
        PaymentMethod method,
        string customerPhoneNumber,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        CheckoutSession? session = await FindAsync(sessionId, cancellationToken);
        if (session is null)
        {
            return Result.Failure(PaymentErrors.SessionNotFound);
        }

        await using AsyncServiceScope scope = OpenScope(session);
        Result<IdempotentAnswer<PaymentView>> result =
            await scope.ServiceProvider.GetRequiredService<CheckoutHandler>().PayAsync(
                session,
                method,
                customerPhoneNumber,
                idempotencyKey,
                Activity.Current?.TraceId.ToString(),
                cancellationToken);
        return result.IsSuccess ? Result.Success() : Result.Failure(result.Error);
    }

    private async Task<CheckoutSession?> FindAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Find a checkout session");
        DateTimeOffset oldest = timeProvider.GetUtcNow() - ReadableAfterExpiry;
        return await scope.ServiceProvider.GetRequiredService<PaymentsDbContext>().CheckoutSessions.AsNoTracking()
            .SingleOrDefaultAsync(row => row.Id == sessionId && row.ExpiresAt > oldest, cancellationToken);
    }

    private AsyncServiceScope OpenScope(CheckoutSession session)
    {
        AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UseMerchant(session.MerchantId);
        return scope;
    }
}
