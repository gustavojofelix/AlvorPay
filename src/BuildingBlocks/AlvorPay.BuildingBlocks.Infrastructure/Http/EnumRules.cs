using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using FluentValidation;

namespace AlvorPay.BuildingBlocks.Infrastructure.Http;

public static class EnumRules
{
    /// <summary>Accepts exactly the values that the API returns, such as <c>SUCCEEDED</c>.</summary>
    public static IRuleBuilderOptions<T, string?> MustBe<T, TEnum>(this IRuleBuilder<T, string?> rule)
        where TEnum : struct, Enum =>
        rule.Must(text => EnumText.Parse<TEnum>(text) is not null).WithMessage(
            $"Must be one of {string.Join(", ", Enum.GetValues<TEnum>().Select(value => value.ToText()))}.");
}
