using System.ComponentModel.DataAnnotations;
namespace AddisEats.Api.Models;

/// <summary>Details required to place an AddisEats order.</summary>
public sealed class CreateOrderRequest
{
    /// <example>7</example>
    [Range(1, int.MaxValue)]
    public int RestaurantId { get; set; }

    /// <example>[{"menuItemId":12,"quantity":2}]</example>
    [Required, MinLength(1)]
    public List<CreateOrderItemRequest> Items { get; set; } = [];
}

/// <summary>A menu item and quantity in an order.</summary>
public sealed class CreateOrderItemRequest
{
    /// <example>12</example>
    [Range(1, int.MaxValue)]
    public int MenuItemId { get; set; }

    /// <example>2</example>
    [Range(1, 20)]
    public int Quantity { get; set; }
}
