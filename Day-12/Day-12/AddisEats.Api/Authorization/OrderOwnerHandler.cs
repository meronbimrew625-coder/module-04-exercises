using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Authorization;

/// <summary>Allows a customer to read an order they placed.</summary>
public sealed class OrderOwnerHandler : AuthorizationHandler<ReadOrderRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ReadOrderRequirement requirement,
        Order order)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? context.User.FindFirstValue("sub");

        if (!string.IsNullOrWhiteSpace(userId) && userId == order.CustomerId)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
