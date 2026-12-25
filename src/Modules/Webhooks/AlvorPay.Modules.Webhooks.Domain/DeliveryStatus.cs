namespace AlvorPay.Modules.Webhooks.Domain;

public enum DeliveryStatus
{
    /// <summary>Waiting for its first or next attempt.</summary>
    Pending,

    /// <summary>The merchant answered with a 2xx status.</summary>
    Delivered,

    /// <summary>Every attempt failed. A person can send it again.</summary>
    Dead,

    /// <summary>The endpoint was removed before the delivery succeeded.</summary>
    Cancelled,
}
