namespace AlvorPay.IntegrationTests.Webhooks;

public sealed record ReceivedWebhook(string Path, string Body, string EventId, string Timestamp, string Signature);
