using Microsoft.AspNetCore.Mvc;
namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Restaurants")]
public sealed class RestaurantsController : ControllerBase
{
    /// <summary>Lists the sample restaurants.</summary>
    /// <response code="200">Returns the restaurant list.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
    public IActionResult Get() => Ok(new[] {
        new { Id = 7, Name = "Addis Traditional Kitchen" },
        new { Id = 8, Name = "Bole Bistro" }
    });
}
