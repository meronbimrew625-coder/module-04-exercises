using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models;

public sealed class PlaceOrderRequest : IValidatableObject
{
    [Required(ErrorMessage = "RestaurantId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "RestaurantId must be a positive number.")]
    public int RestaurantId { get; set; }

    [Required(ErrorMessage = "CustomerName is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "CustomerName must be between 2 and 80 characters.")]
    [MinLength(2, ErrorMessage = "CustomerName must contain at least 2 characters.")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "CustomerPhone is required.")]
    [EthiopianMobile(ErrorMessage = "CustomerPhone must be an Ethiopian mobile number in an accepted format.")]
    public string CustomerPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Items are required.")]
    [MinLength(1, ErrorMessage = "An order must contain at least one menu item.")]
    public List<OrderItemRequest> Items { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Items.Any(item => item.Quantity > 20))
        {
            yield return new ValidationResult(
                "No single menu item may have a quantity greater than 20.",
                [nameof(Items)]);
        }

        if (Items.GroupBy(item => item.MenuItemId).Any(group => group.Count() > 1))
        {
            yield return new ValidationResult(
                "Include each menu item once and increase its quantity instead of repeating it.",
                [nameof(Items)]);
        }
    }
}

public sealed class OrderItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "MenuItemId must be a positive number.")]
    public int MenuItemId { get; set; }

    [Range(1, 20, ErrorMessage = "Quantity must be between 1 and 20.")]
    public int Quantity { get; set; }
}
