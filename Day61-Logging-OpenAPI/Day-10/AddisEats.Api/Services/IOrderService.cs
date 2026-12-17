using AddisEats.Api.Models;
namespace AddisEats.Api.Services;

public interface IOrderService
{
    OrderDto? Find(int id);
    OrderDto Create(CreateOrderRequest request);
}
