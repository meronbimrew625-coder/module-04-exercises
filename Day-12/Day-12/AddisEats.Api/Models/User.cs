namespace AddisEats.Api.Models;

public sealed class User
{
    public required string Id { get; init; }
    public required string MobileNumber { get; init; }
    public required string PasswordHash { get; set; }
    public required string Role { get; init; }
    public string? RestaurantId { get; init; }
    public bool RestaurantVerified { get; init; }
}
