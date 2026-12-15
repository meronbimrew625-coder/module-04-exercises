using AddisEats.Api.Validation;

namespace AddisEats.Api.Models;

public sealed class EtbAmountValidationDemo
{
    [EtbAmount(ErrorMessage = "Amount must be positive and use no more than two decimal places.")]
    public decimal Amount { get; set; }
}
