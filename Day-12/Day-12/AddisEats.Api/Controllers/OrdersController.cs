using AddisEats.Api.Authorization;
using AddisEats.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
[Authorize]
public sealed class OrdersController(DemoStore store, IAuthorizationService authorization) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<string[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<IReadOnlyList<string>> GetMine()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        if (role == "Restaurant")
        {
            var restaurantId = User.FindFirst("restaurant_id")?.Value;
            return Ok(store.Orders.Where(o => o.RestaurantId == restaurantId).Select(o => o.Id).ToArray());
        }

        return Ok(store.Orders.Where(o => o.CustomerId == userId).Select(o => o.Id).ToArray());
    }

    [HttpGet("{id}")]
    [ProducesResponseType<object>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOne(string id)
    {
        var order = store.FindOrder(id);
        if (order is null)
            return NotFound();

        // The owner and restaurant handlers are both evaluated for this resource.
        // Either handler may satisfy the shared ReadOrderRequirement.
        var result = await authorization.AuthorizeAsync(User, order, "ReadOrder");
        if (!result.Succeeded)
            return Forbid();

        return Ok(new
        {
            order.Id,
            order.CustomerId,
            order.RestaurantId,
            order.Description,
            order.TotalEtb
        });
    }
}
