using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AlvorPay.BuildingBlocks.Infrastructure.Persistence;

/// <summary>Stores enums as readable text, such as <c>AMOUNT_MISMATCH</c>, limited by a check constraint.</summary>
public static class EnumText
{
    public static PropertyBuilder<TEnum> HasEnumText<TEnum>(this PropertyBuilder<TEnum> property)
        where TEnum : struct, Enum =>
        property.HasMaxLength(40).HasConversion(Converter<TEnum>());

    public static PropertyBuilder<TEnum?> HasEnumText<TEnum>(this PropertyBuilder<TEnum?> property)
        where TEnum : struct, Enum =>
        property.HasMaxLength(40).HasConversion(Converter<TEnum>());

    /// <summary>Builds the condition that a column holds one of the enum's values.</summary>
    public static string Check<TEnum>(string column)
        where TEnum : struct, Enum =>
        $"{column} IN ({string.Join(", ", Enum.GetValues<TEnum>().Select(value => $"'{ToText(value)}'"))})";

    private static ValueConverter<TEnum, string> Converter<TEnum>()
        where TEnum : struct, Enum =>
        new(value => ToText(value), text => Enum.Parse<TEnum>(text.Replace("_", string.Empty), true));

    /// <returns>Null unless the text is exactly one of the enum's values.</returns>
    public static TEnum? Parse<TEnum>(string? text)
        where TEnum : struct, Enum
    {
        foreach (TEnum value in Enum.GetValues<TEnum>())
        {
            if (value.ToText() == text)
            {
                return value;
            }
        }

        return null;
    }

    /// <summary>The text that the database and the API use, such as <c>AMOUNT_MISMATCH</c>.</summary>
    public static string ToText<TEnum>(this TEnum value)
        where TEnum : struct, Enum
    {
        StringBuilder text = new();
        foreach (char letter in value.ToString())
        {
            if (char.IsUpper(letter) && text.Length > 0)
            {
                text.Append('_');
            }

            text.Append(char.ToUpperInvariant(letter));
        }

        return text.ToString();
    }
}
