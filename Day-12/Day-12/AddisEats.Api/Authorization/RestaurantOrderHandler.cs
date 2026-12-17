using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Authorization;

/// <summary>Allows a restaurant account to read orders placed with that restaurant.</summary>
public sealed class RestaurantOrderHandler : AuthorizationHandler<ReadOrderRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ReadOrderRequirement requirement,
        Order order)
    {
        if (!context.User.IsInRole("Restaurant"))
            return Task.CompletedTask;

        var restaurantId = context.User.FindFirstValue("restaurant_id");
        if (!string.IsNullOrWhiteSpace(restaurantId) && restaurantId == order.RestaurantId)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
