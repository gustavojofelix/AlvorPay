namespace AlvorPay.BuildingBlocks.Contracts;

/// <summary>Thrown by a handler when retrying cannot help. The message goes straight to the dead-letter queue.</summary>
public sealed class PermanentMessageException : Exception
{
    public PermanentMessageException(string message)
        : base(message)
    {
    }

    public PermanentMessageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
