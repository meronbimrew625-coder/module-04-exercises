using AddisEats.Api.Filters;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/restaurants")]
public sealed class RestaurantsController : ControllerBase
{
    private static readonly List<RestaurantDto> Restaurants =
    [
        new(1, "Blue Nile", "Bole", 45m),
        new(2, "Addis Kitchen", "Piassa", 35m),
        new(3, "Habesha Table", "Bole", 50m),
        new(4, "Pasta House", "Kazanchis", 30m)
    ];

    [HttpGet]
    [AllowedQueryParameters("area", "maxFeeEtb", "page", "limit")]
    [ProducesResponseType(typeof(IEnumerable<RestaurantDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<RestaurantDto>> Search([FromQuery] RestaurantQuery query)
    {
        if (query.Page < 1 || query.Limit is < 1 or > 100 || query.MaxFeeEtb < 0)
            return BadRequest(new ProblemDetails
            {
                Status = 400,
                Title = "Invalid query",
                Detail = "Page must be at least 1, limit must be 1-100, and maxFeeEtb cannot be negative."
            });

        var results = Restaurants.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(query.Area))
            results = results.Where(r => r.Area.Equals(query.Area, StringComparison.OrdinalIgnoreCase));
        if (query.MaxFeeEtb.HasValue)
            results = results.Where(r => r.DeliveryFeeEtb <= query.MaxFeeEtb.Value);

        return Ok(results.Skip((query.Page - 1) * query.Limit).Take(query.Limit));
    }

    [HttpGet("{id:int}")]
    [AllowedQueryParameters]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<RestaurantDto> GetById(int id)
    {
        var restaurant = Restaurants.FirstOrDefault(r => r.Id == id);
        return restaurant is null ? NotFound(new ProblemDetails
        {
            Status = 404, Title = "Restaurant not found",
            Detail = $"No restaurant exists with id {id}."
        }) : Ok(restaurant);
    }
}
