using AddisEats.Api.Models;using AddisEats.Api.Services;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using System.Security.Claims;
namespace AddisEats.Api.Controllers;
[ApiController][Route("api/v1/orders")][Authorize]
public sealed class OrdersController(IOrderService orders):ControllerBase{
 [HttpGet][ProducesResponseType(typeof(IEnumerable<OrderDto>),200)][ProducesResponseType(typeof(ProblemDetails),401)]
 public ActionResult<IEnumerable<OrderDto>> Get(){var id=User.FindFirstValue("sub")??User.FindFirstValue(ClaimTypes.NameIdentifier)!;return Ok(orders.GetForUser(id));}
}
