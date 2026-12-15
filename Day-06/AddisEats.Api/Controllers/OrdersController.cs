using AddisEats.Api.Entities;
using Microsoft.AspNetCore.Mvc;
namespace AddisEats.Api.Controllers;
[ApiController]
[Route("api/v1/orders")]
public class OrdersController : ControllerBase {
 private static readonly List<Order> Data=[new(){Id=1,RestaurantId=1,CustomerName="Demo Customer"}];
 [HttpGet("{id:int}")] public ActionResult<Order> GetById(int id) {
  var order=Data.FirstOrDefault(x=>x.Id==id); return order is null ? NotFound() : Ok(order);
 }
 [HttpPost] public ActionResult<Order> Create(CreateOrderRequest request) {
  var order=new Order{Id=Data.Count==0?1:Data.Max(x=>x.Id)+1,RestaurantId=request.RestaurantId,CustomerName=request.CustomerName,DeliveryNote=request.DeliveryNote};
  Data.Add(order); return CreatedAtAction(nameof(GetById),new{id=order.Id},order);
 }
}
public record CreateOrderRequest(int RestaurantId,string CustomerName,string? DeliveryNote);