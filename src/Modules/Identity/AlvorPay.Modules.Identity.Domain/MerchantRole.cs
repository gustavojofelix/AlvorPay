namespace AlvorPay.Modules.Identity.Domain;

/// <summary>What a person may do for one merchant.</summary>
public enum MerchantRole
{
    Owner,
    Administrator,
    Developer,
    Finance,
    Viewer,
}
