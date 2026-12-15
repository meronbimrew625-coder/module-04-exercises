namespace AddisEats.Api.Models;

public sealed record Order(
    int Id,
    int RestaurantId,
    string CustomerName,
    string CustomerPhone,
    decimal TotalEtb,
    OrderStatus Status,
    DateTime CreatedAtUtc);
