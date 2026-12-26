using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Providers.Application;

/// <summary>Implemented only by adapters whose provider sends results that can be authenticated.</summary>
public interface IProviderCallbackReader
{
    /// <returns>Null unless the message is proven to come from the provider and is recent.</returns>
    VerifiedCallback? Read(ProviderCallback callback);
}
