using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Models;

// CustomerId and TotalEtb are intentionally absent. Both are server-controlled.
public sealed class PlaceOrderRequest
{
    [Required, MaxLength(40)]
    public string RestaurantId { get; init; } = "";

    [Required, MinLength(1), MaxLength(20)]
    public List<OrderLineRequest> Items { get; init; } = [];
}

public sealed class OrderLineRequest
{
    [Required, MaxLength(40)]
    public string MenuItemId { get; init; } = "";

    [Range(1, 50)]
    public int Quantity { get; init; }
}
