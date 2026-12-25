namespace AlvorPay.Modules.Webhooks.Application;

public sealed record ProtectedSecret(string EncryptionKeyId, byte[] EncryptedValue);
