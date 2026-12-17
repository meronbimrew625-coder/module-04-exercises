using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Models;

public sealed class LoginRequest
{
    [Required, MaxLength(20)]
    public string MobileNumber { get; init; } = "";

    [Required, MaxLength(100)]
    public string Password { get; init; } = "";
}
