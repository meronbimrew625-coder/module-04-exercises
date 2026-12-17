using System.Security.Claims;
using AddisEats.Api.Data;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
[Authorize]
public sealed class OrdersController(DemoStore store) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting("OrderLimit")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult Place(PlaceOrderRequest request)
    {
        // Identity is taken from the authenticated token, never from request JSON.
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var order = new
        {
            id = Guid.NewGuid().ToString("N"),
            customerId,
            request.RestaurantId,
            items = request.Items,
            status = "Pending"
        };
        store.Orders.Add(order);
        return StatusCode(StatusCodes.Status201Created, order);
    }

    [HttpGet]
    [ProducesResponseType<object[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Get([FromQuery] PagedRequest request)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var data = store.Orders.Skip((page - 1) * pageSize).Take(pageSize).ToArray();
        return Ok(new { page, pageSize, items = data });
    }
}
