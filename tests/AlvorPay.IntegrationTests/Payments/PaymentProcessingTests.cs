using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Application.Processing;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure.Processing;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Mock;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;

namespace AlvorPay.IntegrationTests.Payments;

public sealed class PaymentProcessingTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(MockScenario.Success, PaymentStatus.Succeeded, PaymentStatus.Succeeded)]
    [InlineData(MockScenario.InsufficientFunds, PaymentStatus.Failed, PaymentStatus.Failed)]
    [InlineData(MockScenario.AcceptedThenSuccess, PaymentStatus.Processing, PaymentStatus.Succeeded)]
    [InlineData(MockScenario.LostAnswerAfterCollecting, PaymentStatus.Processing, PaymentStatus.Succeeded)]
    [InlineData(MockScenario.LostRequest, PaymentStatus.Processing, PaymentStatus.Failed)]
    [InlineData(MockScenario.NeverKnown, PaymentStatus.Processing, PaymentStatus.Processing)]
    [InlineData(MockScenario.WrongAmount, PaymentStatus.Processing, PaymentStatus.Processing)]
    [InlineData(MockScenario.CustomerDoesNotRespond, PaymentStatus.Pending, PaymentStatus.Expired)]
    public async Task Each_provider_behaviour_leads_to_the_right_status(
        MockScenario scenario,
        PaymentStatus afterSubmission,
        PaymentStatus afterCheck)
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreateAsync(scenario);

        await tester.ProcessAsync();
        PaymentStatus submitted = (await tester.LoadAsync(id)).Status;
        await tester.ProcessLaterAsync();
        Payment payment = await tester.LoadAsync(id);

        Assert.Equal(afterSubmission, submitted);
        Assert.Equal(afterCheck, payment.Status);
        Assert.Single(tester.Provider.Submissions);
        Assert.Equal(payment.Status, payment.Transitions.OrderBy(step => step.Id).Last().ToStatus);
        Assert.Equal(scenario == MockScenario.WrongAmount, payment.Reviews.Count == 1);
    }

    [Fact]
    public async Task A_crash_after_the_provider_charged_does_not_charge_again()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreateAsync();
        PaymentWork work = (await tester.Processor.BeginAsync(Cancellation))!;
        await tester.Processor.CallProviderAsync(work, Cancellation);

        // The worker stops here, before saving the result. Nothing happens until its reservation ends.
        Assert.False(await tester.Processor.ProcessNextAsync(Cancellation));
        await tester.ProcessLaterAsync();
        Payment payment = await tester.LoadAsync(id);

        Assert.Equal(PaymentStatus.Succeeded, payment.Status);
        Assert.Single(tester.Provider.Submissions);
        Assert.Null(Assert.Single(payment.Attempts).AnsweredAt);
    }

    [Fact]
    public async Task A_crash_before_the_provider_was_called_does_not_submit_later()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreateAsync();
        await tester.Processor.BeginAsync(Cancellation);

        await tester.ProcessLaterAsync();

        Assert.Equal(PaymentStatus.Failed, (await tester.LoadAsync(id)).Status);
        Assert.Empty(tester.Provider.Submissions);
    }

    [Fact]
    public async Task Several_workers_submit_each_payment_once()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        for (int i = 0; i < 20; i++)
        {
            await tester.CreateAsync();
        }

        await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => tester.ProcessAsync()));
        await tester.ProcessAsync();

        Assert.Equal(20, tester.Provider.Submissions.Count);
        Assert.Equal(20, tester.Provider.Submissions.Distinct().Count());
        Assert.Equal(20, await CountAsync(tester, PaymentStatus.Succeeded));
    }

    [Fact]
    public async Task A_payment_that_waited_too_long_expires_without_being_submitted()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreateAsync();

        await tester.ProcessLaterAsync();

        Assert.Equal(PaymentStatus.Expired, (await tester.LoadAsync(id)).Status);
        Assert.Empty(tester.Provider.Submissions);
    }

    [Fact]
    public async Task An_unknown_outcome_reaches_the_review_list_and_stays_open()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Assert.Equal("No payment needs a review.", await tester.Harness.RunAsync("list-payment-reviews"));
        Guid id = await tester.CreateAsync(MockScenario.NeverKnown);
        await tester.ProcessAsync();
        for (int i = 0; i < Payment.ChecksBeforeReview + 1; i++)
        {
            await tester.ProcessLaterAsync();
        }

        Payment payment = await tester.LoadAsync(id);
        string reviews = await tester.Harness.RunAsync("list-payment-reviews");

        Assert.Equal(PaymentStatus.Processing, payment.Status);
        Assert.NotNull(payment.NextActionAt);
        Assert.Equal(ReviewReason.OutcomeUnknown, Assert.Single(payment.Reviews).Reason);
        Assert.Contains(id.ToString(), reviews, StringComparison.Ordinal);
        Assert.DoesNotContain("258841234", reviews, StringComparison.Ordinal);
    }

    [Fact]
    public async Task One_provider_reference_cannot_complete_two_payments()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        await tester.CreateAsync();
        await tester.CreateAsync();
        PaymentWork first = (await tester.Processor.BeginAsync(Cancellation))!;
        PaymentWork second = (await tester.Processor.BeginAsync(Cancellation))!;
        ProviderResult result = new(ProviderOutcome.Succeeded, "SAME", new Money(15000, Currency.Mzn));

        await tester.Processor.RecordAsync(first, result, Cancellation);
        await tester.Processor.RecordAsync(second, result, Cancellation);
        Payment refused = await tester.LoadAsync(second.PaymentId);

        Assert.NotEqual(first.PaymentId, second.PaymentId);
        Assert.Equal(PaymentStatus.Succeeded, (await tester.LoadAsync(first.PaymentId)).Status);
        Assert.Equal(PaymentStatus.Processing, refused.Status);
        Assert.Null(refused.ProviderReference);
        Assert.Equal(ReviewReason.ReferenceMismatch, Assert.Single(refused.Reviews).Reason);
    }

    [Fact]
    public async Task Conflicting_results_at_the_same_time_leave_one_final_status_and_a_review()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        await tester.CreateAsync();
        PaymentWork work = (await tester.Processor.BeginAsync(Cancellation))!;
        ProviderResult succeeded = new(ProviderOutcome.Succeeded, "REF", new Money(15000, Currency.Mzn));
        ProviderResult failed = new(ProviderOutcome.Failed, FailureReason: FailureReasons.ProviderRejected);

        await Task.WhenAll(
            tester.Processor.RecordAsync(work, succeeded, Cancellation),
            tester.Processor.RecordAsync(work, failed, Cancellation));
        Payment payment = await tester.LoadAsync(work.PaymentId);

        Assert.Single(payment.Transitions, step => step.ToStatus.IsFinal());
        PaymentReview review = Assert.Single(payment.Reviews);
        Assert.Equal(ReviewReason.ContradictsFinalStatus, review.Reason);
        Assert.Equal(1, await CountEventsAsync(tester, "payments.payment-finished"));

        await tester.Harness.RunAsync("close-payment-review", review.Id.ToString(), "Checked with the provider");
        Assert.Equal("No payment needs a review.", await tester.Harness.RunAsync("list-payment-reviews"));
        Assert.Equal(1, await CountEventsAsync(tester, "audit.administrative-action-performed"));
    }

    [Theory]
    [InlineData("DELETE FROM payments.payments")]
    [InlineData("DELETE FROM payments.payment_attempts")]
    [InlineData("DELETE FROM payments.payment_transitions")]
    [InlineData("DELETE FROM payments.payment_reviews")]
    [InlineData("UPDATE payments.payment_transitions SET reason = 'x'")]
    [InlineData("TRUNCATE payments.payments CASCADE")]
    [InlineData("DELETE FROM payments.refunds")]
    [InlineData("UPDATE payments.refund_transitions SET reason = 'x'")]
    [InlineData("DELETE FROM payments.provider_callbacks")]
    [InlineData("UPDATE payments.payments SET reserved_refund_minor_units = amount_minor_units + 1")]
    [InlineData("UPDATE payments.payments SET refunded_minor_units = 1")]
    [InlineData("UPDATE payments.payments SET amount_minor_units = 0")]
    [InlineData("UPDATE payments.payments SET status = 'PAID'")]
    [InlineData("INSERT INTO payments.payment_attempts SELECT gen_random_uuid(), payment_id, merchant_id, provider_code, 'second', started_at FROM payments.payment_attempts")]
    public async Task The_database_protects_financial_history_even_from_its_owner(string sql)
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        await tester.CreateAsync();
        await tester.ProcessAsync();
        await using NpgsqlCommand command = tester.Harness.Owner.CreateCommand(sql);

        await Assert.ThrowsAsync<PostgresException>(() => command.ExecuteNonQueryAsync(Cancellation));
    }

    [Fact]
    public async Task Maintenance_removes_only_expired_idempotency_keys()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        await tester.CreateAsync();
        using PaymentsMaintenance maintenance = ActivatorUtilities.CreateInstance<PaymentsMaintenance>(
            tester.Harness.Services, NullLogger<PaymentsMaintenance>.Instance);

        await maintenance.RunOnceAsync(Cancellation);
        int kept = await CountKeysAsync(tester);
        tester.Harness.Time.Advance(TimeSpan.FromDays(7));
        await maintenance.RunOnceAsync(Cancellation);

        Assert.Equal(1, kept);
        Assert.Equal(0, await CountKeysAsync(tester));
    }

    [Fact]
    public async Task The_worker_completes_payments_by_itself()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreateAsync();
        await tester.Harness.StartWorkerAsync();

        string? status = null;
        for (Stopwatch time = Stopwatch.StartNew(); status != "SUCCEEDED" && time.Elapsed.TotalSeconds < 30;)
        {
            await Task.Delay(100, Cancellation);
            status = (await tester.Client.GetFromJsonAsync<JsonElement>($"/api/v1/payments/{id}", Cancellation))
                .GetProperty("status").GetString();
        }

        Assert.Equal("SUCCEEDED", status);
    }

    private static async Task<int> CountAsync(PaymentTester tester, PaymentStatus status)
    {
        await using AsyncServiceScope scope = tester.Harness.CreateScope(platform: true);
        return await scope.ServiceProvider.GetRequiredService<PaymentsDbContext>().Payments
            .CountAsync(payment => payment.Status == status, Cancellation);
    }

    private static async Task<int> CountEventsAsync(PaymentTester tester, string type)
    {
        await using AsyncServiceScope scope = tester.Harness.CreateScope(platform: true);
        return await scope.ServiceProvider.GetRequiredService<PaymentsDbContext>()
            .Set<OutboxMessage>().CountAsync(message => message.EventType == type, Cancellation);
    }

    private static async Task<int> CountKeysAsync(PaymentTester tester)
    {
        await using AsyncServiceScope scope = tester.Harness.CreateScope(platform: true);
        return await scope.ServiceProvider.GetRequiredService<PaymentsDbContext>()
            .Set<IdempotencyRecord>().CountAsync(Cancellation);
    }
}
