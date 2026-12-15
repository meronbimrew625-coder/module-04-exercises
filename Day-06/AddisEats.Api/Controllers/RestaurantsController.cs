using AddisEats.Api.Dtos;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;
namespace AddisEats.Api.Controllers;
[ApiController]
[Route("api/v1/restaurants")]
public class RestaurantsController(IRestaurantService service) : ControllerBase {
 [HttpGet] public ActionResult<IReadOnlyList<RestaurantDto>> Search([FromQuery] RestaurantQuery query) {
  if(query.Page<1) return BadRequest("Page must be at least 1.");
  if(query.Limit<1 || query.Limit>50) return BadRequest("Limit must be between 1 and 50.");
  return Ok(service.Search(query).Select(x=>x.ToDto()).ToList());
 }
 [HttpGet("{id:int}")] public ActionResult<RestaurantDto> GetOne(int id) {
  var item=service.GetById(id); if(item is null) return NotFound(); return Ok(item.ToDto());
 }
 [HttpGet("by-name/{name:alpha}")] public IActionResult ByName(string name)=>Ok(new{name,note="Distinct literal route example"});
}