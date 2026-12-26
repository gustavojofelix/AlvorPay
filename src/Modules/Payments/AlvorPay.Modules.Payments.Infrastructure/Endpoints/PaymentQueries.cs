using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Refunds;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

/// <summary>
/// Reads that the merchant API, the portal and Alvor staff share. The tenant filter covers the merchant. A
/// merchant's applications are also separate from each other, so the merchant API always names one.
/// </summary>
internal static class PaymentQueries
{
    /// <summary>Reads one payment more than the page, newest first.</summary>
    public static Task<List<Payment>> ListAsync(
        this PaymentsDbContext context,
        PaymentFilter filter,
        Guid? merchantId,
        Guid? applicationId,
        CancellationToken cancellationToken)
    {
        IQueryable<Payment> query = context.Payments.AsNoTracking();
        if (merchantId is not null)
        {
            query = query.Where(payment => payment.MerchantId == merchantId);
        }

        if (applicationId is not null)
        {
            query = query.Where(payment => payment.ApplicationId == applicationId);
        }

        if (filter.MerchantReference is { } reference)
        {
            query = query.Where(payment => payment.MerchantReference == reference);
        }

        if (EnumText.Parse<PaymentStatus>(filter.Status) is { } status)
        {
            query = query.Where(payment => payment.Status == status);
        }

        if (EnumText.Parse<PaymentMethod>(filter.Method) is { } method)
        {
            query = query.Where(payment => payment.Method == method);
        }

        if (filter.From is { } from)
        {
            DateTimeOffset start = MozambicanDay.StartOf(from);
            query = query.Where(payment => payment.CreatedAt >= start);
        }

        if (filter.To is { } to && to < DateOnly.MaxValue)
        {
            DateTimeOffset end = MozambicanDay.StartOf(to.AddDays(1));
            query = query.Where(payment => payment.CreatedAt < end);
        }

        // IDs begin with their creation time, so ordering by ID orders by age.
        if (filter.Cursor is { } cursor)
        {
            query = query.Where(payment => payment.Id < cursor);
        }

        return query.OrderByDescending(payment => payment.Id).Take(filter.GetPageSize() + 1)
            .ToListAsync(cancellationToken);
    }

    public static async Task<PaymentView?> FindViewAsync(
        this PaymentsDbContext context,
        Guid paymentId,
        Guid? applicationId,
        CancellationToken cancellationToken)
    {
        Payment? payment = await context.Payments.AsNoTracking().SingleOrDefaultAsync(
            row => row.Id == paymentId && (applicationId == null || row.ApplicationId == applicationId),
            cancellationToken);
        return payment is null ? null : PaymentView.From(payment);
    }

    /// <summary>The status changes of a payment, oldest first. Read the payment first to check access.</summary>
    public static async Task<IReadOnlyList<PaymentEventResponse>> GetEventsAsync(
        this PaymentsDbContext context,
        Guid paymentId,
        CancellationToken cancellationToken)
    {
        List<PaymentTransition> rows = await context.Transitions.AsNoTracking()
            .Where(row => row.PaymentId == paymentId).OrderBy(row => row.OccurredAt).ToListAsync(cancellationToken);

        // Creating and queueing happen at the same moment, and only the first has no earlier status.
        return
        [
            .. rows.OrderBy(row => row.OccurredAt).ThenBy(row => row.FromStatus is null ? 0 : 1)
                .ThenBy(row => row.ToStatus)
                .Select(PaymentEventResponse.From),
        ];
    }

    public static async Task<IReadOnlyList<RefundView>> GetRefundsAsync(
        this PaymentsDbContext context,
        Guid paymentId,
        CancellationToken cancellationToken)
    {
        List<Refund> rows = await context.Refunds.AsNoTracking()
            .Where(refund => refund.PaymentId == paymentId).OrderBy(refund => refund.Id).ToListAsync(cancellationToken);
        return [.. rows.Select(RefundView.From)];
    }
}
