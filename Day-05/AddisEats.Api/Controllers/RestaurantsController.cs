using AddisEats.Api.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/restaurants")]
public class RestaurantsController(IRestaurantService restaurantService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<RestaurantDto>> GetRestaurants(
        [FromQuery] string? area,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 5)
    {
        if (page < 1)
            return BadRequest("Page must be 1 or greater.");
        if (limit < 1 || limit > 50)
            return BadRequest("Limit must be between 1 and 50.");

        var result = restaurantService.Search(area, page, limit)
            .Select(restaurant => restaurant.ToDto())
            .ToList();

        return Ok(result);
    }

    [HttpGet("{id:int}/menu")]
    public IActionResult GetRestaurantMenu(int id)
    {
        var menu = restaurantService.GetMenuByRestaurantId(id);
        if (menu is null)
            return NotFound();

        return Ok(menu);
    }
}
