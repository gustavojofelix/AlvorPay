namespace AlvorPay.BuildingBlocks.Domain.Tenancy;

/// <summary>Data that belongs to one merchant and that no other merchant may see or change.</summary>
public interface IMerchantOwned
{
    Guid MerchantId { get; }
}
