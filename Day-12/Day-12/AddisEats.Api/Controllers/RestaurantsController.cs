using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/restaurants")]
[Authorize]
public sealed class RestaurantsController : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<string[]>(StatusCodes.Status200OK)]
    public ActionResult<string[]> Browse() =>
        Ok(new[] { "Addis Kitchen", "Habesha Taste", "Blue Nile Restaurant" });
}
