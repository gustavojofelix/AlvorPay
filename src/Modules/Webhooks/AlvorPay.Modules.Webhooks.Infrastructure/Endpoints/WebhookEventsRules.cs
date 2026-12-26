using AlvorPay.Modules.Webhooks.Domain;
using FluentValidation;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints;

internal static class WebhookEventsRules
{
    public static void MustBeEvents<T>(this IRuleBuilder<T, IReadOnlyList<string>?> rule) =>
        rule.Must(events => WebhookEndpoint.AreAcceptable(events!)).WithMessage(
            $"Choose at least one, without repeating any, from {string.Join(", ", WebhookEventTypes.All)}.");
}
