using AddisEats.Api.Data;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/menus")]
[Authorize]
public sealed class MenusController(DemoStore store) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<string[]>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<string>> Browse() => Ok(store.Menus);

    [HttpPost]
    [Authorize(Roles = "Restaurant")]
    [ProducesResponseType<string>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<string> Create(CreateMenuRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.PriceEtb <= 0)
            return BadRequest("A menu name and positive price are required.");

        store.AddMenu(request.Name);
        return CreatedAtAction(nameof(Browse), new { }, request.Name);
    }

    [HttpPost("verified-special")]
    [Authorize(Policy = "VerifiedRestaurant")]
    [ProducesResponseType<string>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<string> CreateVerifiedSpecial(CreateMenuRequest request)
    {
        store.AddMenu(request.Name);
        return CreatedAtAction(nameof(Browse), new { }, request.Name);
    }
}
