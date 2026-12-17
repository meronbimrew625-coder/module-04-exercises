using AddisEats.Api.Models;
namespace AddisEats.Api.Services;
public interface IOrderService { IEnumerable<OrderDto> GetForUser(string userId); }
public sealed class OrderService:IOrderService { public IEnumerable<OrderDto> GetForUser(string userId)=>[new(501,"Sample order for authenticated user",250m)]; }
