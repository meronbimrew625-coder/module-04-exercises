using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Models;

// Role is deliberately absent: clients must never choose their own authorization role.
public sealed class RegisterRequest
{
    [Required, RegularExpression(@"^\+251[79]\d{8}$")]
    public string MobileNumber { get; init; } = "";

    [Required, MinLength(10), MaxLength(100)]
    public string Password { get; init; } = "";
}
