using System.Collections.Concurrent;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Providers.Application;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Providers.Infrastructure.Mock;

/// <summary>
/// Simulates a mobile money provider for development and tests. It keeps its records in memory, so
/// restarting the worker makes it forget earlier payments. It does not imitate any real provider.
/// </summary>
public sealed class MockPaymentProvider : IPaymentProvider, IPaymentStatusQuery
{
    public const string ProviderCode = "MOCK";

    private readonly ConcurrentDictionary<string, PaymentSubmission> _received = new();
    private readonly ConcurrentQueue<string> _submissions = new();

    public string Code => ProviderCode;

    public IReadOnlyCollection<string> SupportedMethods { get; } = ["MPESA", "EMOLA"];

    public TimeSpan Timeout => TimeSpan.FromSeconds(10);

    /// <summary>The reference of every submission, including repeats, so tests can detect a double charge.</summary>
    public IReadOnlyCollection<string> Submissions => _submissions;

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
        return scenario switch
        {
            MockScenario.LostAnswerAfterCollecting => throw new TimeoutException("Simulated: the answer was lost."),
            MockScenario.AcceptedThenSuccess => Task.FromResult(new ProviderResult(ProviderOutcome.Accepted)),
            MockScenario.CustomerDoesNotRespond =>
                Task.FromResult(new ProviderResult(ProviderOutcome.CustomerActionNeeded)),
            _ => Task.FromResult(GetFinalResult(submission, scenario)),
        };
    }

    public Task<ProviderResult> QueryStatusAsync(string reference, CancellationToken cancellationToken) =>
        Task.FromResult(_received.TryGetValue(reference, out PaymentSubmission? submission)
            ? GetFinalResult(submission, GetScenario(submission))
            : new ProviderResult(ProviderOutcome.Failed, FailureReason: FailureReasons.ProviderRejected));

    private static ProviderResult GetFinalResult(PaymentSubmission submission, MockScenario scenario) =>
        scenario switch
        {
            MockScenario.InsufficientFunds =>
                new ProviderResult(ProviderOutcome.Failed, FailureReason: FailureReasons.InsufficientFunds),
            MockScenario.NeverKnown => ProviderResult.Unknown,
            MockScenario.CustomerDoesNotRespond => new ProviderResult(ProviderOutcome.Expired),
            MockScenario.WrongAmount => Collected(
                submission,
                submission.Amount.Add(new Money(1, submission.Amount.Currency))),
            _ => Collected(submission, submission.Amount),
        };

    private static ProviderResult Collected(PaymentSubmission submission, Money amount) =>
        new(ProviderOutcome.Succeeded, $"MOCK-{submission.Reference}", amount);

    private static MockScenario GetScenario(PaymentSubmission submission) =>
        int.TryParse(submission.CustomerPhoneNumber[^3..], out int digits)
        && Enum.IsDefined((MockScenario)digits)
            ? (MockScenario)digits
            : MockScenario.Success;
}
