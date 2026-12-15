using AddisEats.Api.Models;
using AddisEats.Api.Results;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders) => _orders = orders;

    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<Order> Place([FromBody] PlaceOrderRequest request)
    {
        var result = _orders.Place(request);
        if (!result.IsSuccess)
            return ToProblem(result.Error!);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Order> GetById(int id)
    {
        var order = _orders.GetById(id);
        return order is null
            ? NotFound(new { code = ErrorCatalogue.OrderNotFound.Code, message = ErrorCatalogue.OrderNotFound.Message })
            : Ok(order);
    }

    [HttpGet("debug/throw")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult ThrowForMiddlewareTest() =>
        throw new InvalidOperationException("Deliberate middleware test exception. This detail must not be sent to the client.");

    private ObjectResult ToProblem(Error error)
    {
        var result = new ObjectResult(new
        {
            code = error.Code,
            message = error.Message,
            status = error.Status
        })
        {
            StatusCode = error.Status
        };
        return result;
    }
}
