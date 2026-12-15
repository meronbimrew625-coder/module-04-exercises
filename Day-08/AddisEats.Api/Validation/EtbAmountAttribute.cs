using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace AddisEats.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class EtbAmountAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null) return true;
        if (!decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture),
                NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
            return false;

        return amount > 0 && decimal.Round(amount, 2) == amount;
    }

    public override string FormatErrorMessage(string name) =>
        ErrorMessage ?? $"{name} must be greater than zero and have no more than two decimal places.";
}
