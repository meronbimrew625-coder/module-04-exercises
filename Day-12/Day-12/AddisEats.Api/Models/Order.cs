namespace AddisEats.Api.Models;

public sealed class Order
{
    public required string Id { get; init; }
    public required string CustomerId { get; init; }
    public required string RestaurantId { get; init; }
    public required string Description { get; init; }
    public decimal TotalEtb { get; init; }
}
