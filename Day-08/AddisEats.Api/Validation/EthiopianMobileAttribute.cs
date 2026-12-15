using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class EthiopianMobileAttribute : ValidationAttribute
{
    // Accepted: 09XXXXXXXX, 07XXXXXXXX, +2519XXXXXXXX, +2517XXXXXXXX
    private static readonly Regex Pattern = new(
        @"^(?:(?:09|07)\d{8}|\+251(?:9|7)\d{8})$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public override bool IsValid(object? value)
    {
        if (value is null) return true; // Use [Required] when the value is mandatory.
        return value is string phone && Pattern.IsMatch(phone);
    }
}
