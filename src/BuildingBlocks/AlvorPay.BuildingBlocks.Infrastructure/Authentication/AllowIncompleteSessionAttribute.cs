namespace AlvorPay.BuildingBlocks.Infrastructure.Authentication;

/// <summary>Marks the few endpoints that work before the second factor is confirmed.</summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class AllowIncompleteSessionAttribute : Attribute;
