using AddisEats.Api.Models;
using AddisEats.Api.Results;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Result<Order> Place(PlaceOrderRequest request);
    Order? GetById(int id);
}
