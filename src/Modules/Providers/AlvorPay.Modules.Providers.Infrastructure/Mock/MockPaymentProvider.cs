using System.Collections.Concurrent;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Providers.Application;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Providers.Infrastructure.Mock;

/// <summary>
/// Simulates a mobile money provider for development and tests. It keeps its records in memory, so
/// restarting the worker makes it forget earlier payments. It does not imitate any real provider.
/// </summary>
/// <param name="options">Its callback settings.</param>
/// <param name="callbacks">Sends callbacks. Without it, results are found by status queries only.</param>
/// <param name="timeProvider">Decides whether a callback is recent.</param>
public sealed class MockPaymentProvider(
    MockOptions? options = null,
    MockCallbackSender? callbacks = null,
    TimeProvider? timeProvider = null)
    : IPaymentProvider,
        IPaymentStatusQuery,
        IPaymentCancellation,
        IPaymentRefunds,
        IProviderCallbackReader,
        IPaymentStatements
{
    public const string ProviderCode = "MOCK";

    private readonly ConcurrentDictionary<string, PaymentSubmission> _received = new();
    private readonly ConcurrentDictionary<string, RefundSubmission> _refunds = new();
    private readonly ConcurrentDictionary<string, bool> _cancelled = new();
    private readonly ConcurrentDictionary<string, bool> _waitingForCallback = new();
    private readonly ConcurrentDictionary<string, DateTimeOffset> _receivedAt = new();
    private readonly ConcurrentQueue<string> _submissions = new();
    private readonly ConcurrentQueue<string> _refundSubmissions = new();

    public string Code => ProviderCode;

    public IReadOnlyCollection<string> SupportedMethods { get; } = ["MPESA", "EMOLA"];

    public TimeSpan Timeout => TimeSpan.FromSeconds(10);

    public bool SupportsPartialRefunds => true;

    public bool IsSimulated => true;

    /// <summary>The reference of every submission, including repeats, so tests can detect a double charge.</summary>
    public IReadOnlyCollection<string> Submissions => _submissions;

    /// <summary>The same for refunds, so tests can detect money that was given back twice.</summary>
    public IReadOnlyCollection<string> RefundSubmissions => _refundSubmissions;

    public Task<ProviderResult> SubmitAsync(PaymentSubmission submission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(submission);
        _submissions.Enqueue(submission.Reference);
        MockScenario scenario = GetScenario(submission);
        if (scenario == MockScenario.LostRequest)
        {
            throw new TimeoutException("Simulated: the request did not arrive.");
        }

        _received[submission.Reference] = submission;
        _receivedAt[submission.Reference] = Now;
        switch (scenario)
        {
            case MockScenario.LostAnswerAfterCollecting:
                throw new TimeoutException("Simulated: the answer was lost.");
            case MockScenario.AcceptedThenSuccess:
                return Task.FromResult(new ProviderResult(ProviderOutcome.Accepted));
            case MockScenario.CustomerDoesNotRespond:
                return Task.FromResult(new ProviderResult(ProviderOutcome.CustomerActionNeeded));
            case MockScenario.Callback or MockScenario.RepeatedCallback or MockScenario.ForgedCallback:
                if (callbacks is not null)
                {
                    _waitingForCallback[submission.Reference] = true;
                    _ = SendCallbackLaterAsync(callbacks, submission, scenario);
                }

                return Task.FromResult(new ProviderResult(ProviderOutcome.CustomerActionNeeded));
            default:
                return Task.FromResult(GetFinalResult(submission, scenario));
        }
    }

    public Task<ProviderResult> QueryStatusAsync(string reference, CancellationToken cancellationToken)
    {
        if (_cancelled.ContainsKey(reference))
        {
            return Task.FromResult(new ProviderResult(ProviderOutcome.Cancelled));
        }

        if (_waitingForCallback.ContainsKey(reference))
        {
            return Task.FromResult(new ProviderResult(ProviderOutcome.CustomerActionNeeded));
        }

        return Task.FromResult(_received.TryGetValue(reference, out PaymentSubmission? submission)
            ? GetFinalResult(submission, GetScenario(submission))
            : new ProviderResult(ProviderOutcome.Failed, FailureReason: FailureReasons.ProviderRejected));
    }

    /// <summary>Stops a payment that still waits for the customer. Any other keeps its result.</summary>
    public Task<ProviderResult> CancelAsync(string reference, CancellationToken cancellationToken)
    {
        if (_received.TryGetValue(reference, out PaymentSubmission? submission)
            && GetScenario(submission) is MockScenario.CustomerDoesNotRespond or MockScenario.Callback)
        {
            _cancelled[reference] = true;
        }

        return QueryStatusAsync(reference, cancellationToken);
    }

    public Task<ProviderResult> RefundAsync(RefundSubmission submission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(submission);
        _refundSubmissions.Enqueue(submission.Reference);
        _refunds[submission.Reference] = submission;
        _receivedAt[submission.Reference] = Now;
        return GetRefundScenario(submission) switch
        {
            MockRefundScenario.AcceptedThenSuccess => Task.FromResult(new ProviderResult(ProviderOutcome.Accepted)),
            MockRefundScenario.LostAnswer => throw new TimeoutException("Simulated: the answer was lost."),
            _ => QueryRefundAsync(submission.Reference, cancellationToken),
        };
    }

    public Task<ProviderResult> QueryRefundAsync(string reference, CancellationToken cancellationToken)
    {
        if (!_refunds.TryGetValue(reference, out RefundSubmission? submission))
        {
            return Task.FromResult(
                new ProviderResult(ProviderOutcome.Failed, FailureReason: FailureReasons.ProviderRejected));
        }

        return Task.FromResult(GetRefundScenario(submission) switch
        {
            MockRefundScenario.Refused =>
                new ProviderResult(ProviderOutcome.Failed, FailureReason: FailureReasons.ProviderRejected),
            MockRefundScenario.NeverKnown => ProviderResult.Unknown,
            MockRefundScenario.WrongAmount => Moved(
                reference, submission.Amount.Add(new Money(1, submission.Amount.Currency))),
            _ => Moved(reference, submission.Amount),
        });
    }

    public VerifiedCallback? Read(ProviderCallback callback) => MockCallbacks.Read(
        options?.CallbackSecret ?? string.Empty, callback, Now);

    /// <summary>
    /// Lists what this process remembers. The unclear scenarios appear as money that moved, so that reconciliation
    /// has something to find.
    /// </summary>
    public Task<IReadOnlyList<StatementLine>> GetStatementAsync(
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken)
    {
        IEnumerable<StatementLine> collections = _received.Values
            .Where(submission => !_cancelled.ContainsKey(submission.Reference)
                && !_waitingForCallback.ContainsKey(submission.Reference))
            .SelectMany(ListCollection);
        IEnumerable<StatementLine> refunds = _refunds.Values
            .Where(submission => GetRefundScenario(submission) != MockRefundScenario.Refused)
            .Select(submission => Line(StatementLineKind.Refund, submission.Reference, submission.Amount));
        return Task.FromResult<IReadOnlyList<StatementLine>>(
            [.. collections.Concat(refunds).Where(line => line.OccurredAt >= from && line.OccurredAt < to)]);
    }

    private DateTimeOffset Now => (timeProvider ?? TimeProvider.System).GetUtcNow();

    private static ProviderResult GetFinalResult(PaymentSubmission submission, MockScenario scenario) =>
        scenario switch
        {
            MockScenario.InsufficientFunds =>
                new ProviderResult(ProviderOutcome.Failed, FailureReason: FailureReasons.InsufficientFunds),
            MockScenario.NeverKnown => ProviderResult.Unknown,
            MockScenario.CustomerDoesNotRespond => new ProviderResult(ProviderOutcome.Expired),
            MockScenario.WrongAmount => Moved(
                submission.Reference, submission.Amount.Add(new Money(1, submission.Amount.Currency))),
            _ => Moved(submission.Reference, submission.Amount),
        };

    private static ProviderResult Moved(string reference, Money amount) =>
        new(ProviderOutcome.Succeeded, $"MOCK-{reference}", amount);

    private static MockScenario GetScenario(PaymentSubmission submission) =>
        int.TryParse(submission.CustomerPhoneNumber[^3..], out int digits)
        && Enum.IsDefined((MockScenario)digits)
            ? (MockScenario)digits
            : MockScenario.Success;

    private static MockRefundScenario GetRefundScenario(RefundSubmission submission)
    {
        MockRefundScenario scenario = (MockRefundScenario)(submission.Amount.MinorUnits % 100);
        return Enum.IsDefined(scenario) ? scenario : MockRefundScenario.Success;
    }

    private IEnumerable<StatementLine> ListCollection(PaymentSubmission submission)
    {
        StatementLine line = Line(StatementLineKind.Collection, submission.Reference, submission.Amount);
        StatementLine otherAmount =
            line with { Amount = submission.Amount.Add(new Money(1, submission.Amount.Currency)) };
        return GetScenario(submission) switch
        {
            MockScenario.InsufficientFunds or MockScenario.CustomerDoesNotRespond
                or MockScenario.MissingInStatement => [],
            MockScenario.RepeatedInStatement => [line, line with { EntryId = $"{line.EntryId}-2" }],
            MockScenario.WrongAmount or MockScenario.WrongAmountInStatement => [otherAmount],
            MockScenario.WrongReferenceInStatement => [line with { Reference = $"X{submission.Reference}" }],
            _ => [line],
        };
    }

    private StatementLine Line(StatementLineKind kind, string reference, Money amount) => new(
        $"MOCK-LINE-{reference}", kind, reference, $"MOCK-{reference}", amount, _receivedAt[reference]);

    private async Task SendCallbackLaterAsync(
        MockCallbackSender sender,
        PaymentSubmission submission,
        MockScenario scenario)
    {
        await Task.Delay(options?.CallbackDelay ?? TimeSpan.Zero);
        _waitingForCallback.TryRemove(submission.Reference, out _);
        if (!_cancelled.ContainsKey(submission.Reference))
        {
            await sender.SendAsync(
                submission.Reference,
                GetFinalResult(submission, scenario),
                copies: scenario == MockScenario.RepeatedCallback ? 3 : 1,
                isValid: scenario != MockScenario.ForgedCallback);
        }
    }
}
