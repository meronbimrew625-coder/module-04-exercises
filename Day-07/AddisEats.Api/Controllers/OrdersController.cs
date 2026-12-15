using AddisEats.Api.Filters;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
public sealed class OrdersController : ControllerBase
{
    private static readonly List<OrderDto> Orders =
    [
        new(101, 1, 250m, OrderStatus.Pending),
        new(102, 2, 180m, OrderStatus.Delivered)
    ];

    [HttpGet("{id:int}")]
    [AllowedQueryParameters]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> GetById(int id)
    {
        var order = Orders.FirstOrDefault(o => o.Id == id);
        return order is null ? NotFound(new ProblemDetails
        {
            Status = 404, Title = "Order not found", Detail = $"No order exists with id {id}."
        }) : Ok(order);
    }

    [HttpPost]
    [AllowedQueryParameters]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<OrderDto> Create(CreateOrderRequest request)
    {
        if (request.RestaurantId <= 0 || request.TotalEtb < 0)
            return BadRequest(new ProblemDetails
            {
                Status = 400, Title = "Invalid order",
                Detail = "restaurantId must be positive and totalEtb cannot be negative."
            });

        var order = new OrderDto(Orders.Max(o => o.Id) + 1, request.RestaurantId,
            request.TotalEtb, OrderStatus.Pending);
        Orders.Add(order);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPost("{id:int}/cancellation")]
    [AllowedQueryParameters]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Cancel(int id)
    {
        var index = Orders.FindIndex(o => o.Id == id);
        if (index < 0) return NotFound(new ProblemDetails
        {
            Status = 404, Title = "Order not found", Detail = $"No order exists with id {id}."
        });

        var order = Orders[index];
        if (order.Status == OrderStatus.Delivered)
            return Conflict(new ProblemDetails
            {
                Status = 409, Title = "Order cannot be cancelled",
                Detail = "A delivered order cannot be cancelled."
            });

        Orders[index] = order with { Status = OrderStatus.Cancelled };
        return NoContent();
    }
}
