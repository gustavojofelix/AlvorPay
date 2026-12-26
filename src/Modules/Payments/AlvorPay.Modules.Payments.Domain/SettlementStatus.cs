namespace AlvorPay.Modules.Payments.Domain;

/// <summary>
/// Whether the partner has paid the money to the merchant. It says nothing about the customer, whose side is
/// the payment status.
/// </summary>
public enum SettlementStatus
{
    /// <summary>Nothing was collected.</summary>
    NotDue,

    /// <summary>The customer paid. No partner has confirmed the transfer to the merchant.</summary>
    Awaiting,

    /// <summary>A partner confirmed the transfer. Nothing sets this yet, because no partner is connected.</summary>
    Settled,
}
