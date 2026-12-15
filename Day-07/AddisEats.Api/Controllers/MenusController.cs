using AddisEats.Api.Filters;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/restaurants/{restaurantId:int}/menu")]
public sealed class MenusController : ControllerBase
{
    [HttpGet]
    [AllowedQueryParameters]
    [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
    public IActionResult GetMenu(int restaurantId)
    {
        if (restaurantId <= 0) return NotFound();
        return Ok(Array.Empty<object>());
    }

    [HttpPut]
    [AllowedQueryParameters]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult ReplaceMenu(int restaurantId)
    {
        // Demonstration endpoint only: authorization is not configured in this exercise project.
        return NoContent();
    }
}
