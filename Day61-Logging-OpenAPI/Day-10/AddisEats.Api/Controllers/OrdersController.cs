using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Orders")]
public sealed class OrdersController(IOrderService orders) : ControllerBase
{
    /// <summary>Gets an order by its identifier.</summary>
    /// <param name="id">The order identifier.</param>
    /// <response code="200">Returns the matching order.</response>
    /// <response code="404">The order does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> Get(int id)
    {
        var order = orders.Find(id);
        return order is null ? NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound, Title = "Order not found"
        }) : Ok(order);
    }

    /// <summary>Creates a new order.</summary>
    /// <param name="request">Restaurant and menu item details.</param>
    /// <response code="201">Returns the newly created order.</response>
    /// <response code="400">The request failed validation.</response>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest request)
    {
        var order = orders.Create(request);
        return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
    }
}
