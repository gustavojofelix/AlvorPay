using AlvorPay.Modules.Providers.Application;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Mock;

namespace AlvorPay.ProviderContractTests;

public sealed class MockPaymentProviderTests : PaymentProviderContract
{
    protected override (IPaymentProvider Provider, PaymentSubmission Submission) Arrange(ProviderSituation situation)
    {
        MockScenario scenario = situation switch
        {
            ProviderSituation.Refuses => MockScenario.InsufficientFunds,
            ProviderSituation.LosesTheAnswer => MockScenario.LostAnswerAfterCollecting,
            ProviderSituation.WaitsForTheCustomer => MockScenario.CustomerDoesNotRespond,
            ProviderSituation.AnswersUnclearly => MockScenario.NeverKnown,
            _ => MockScenario.Success,
        };
        return (new MockPaymentProvider(), Submission("MPESA", $"258841234{(int)scenario:000}"));
    }
}
