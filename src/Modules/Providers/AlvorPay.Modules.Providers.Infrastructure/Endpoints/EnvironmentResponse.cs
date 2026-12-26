namespace AlvorPay.Modules.Providers.Infrastructure.Endpoints;

/// <param name="SimulatesPayments">True when payments are simulated and no money moves.</param>
public sealed record EnvironmentResponse(bool SimulatesPayments);
