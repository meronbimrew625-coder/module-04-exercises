using AddisEats.Api.Models;
namespace AddisEats.Api.Services;

public sealed class OrderService(ILogger<OrderService> logger, CorrelationContext correlation) : IOrderService
{
    private static readonly List<OrderDto> Orders = [new OrderDto(1001, 7, 125.50m, "Received")];
    private static int nextId = 1002;

    public OrderDto? Find(int id)
    {
        logger.LogDebug("Looking up order {OrderId} CorrelationId={CorrelationId}", id, correlation.Id);
        var order = Orders.FirstOrDefault(item => item.Id == id);
        if (order is null)
            logger.LogWarning("Order lookup failed for {OrderId} CorrelationId={CorrelationId}", id, correlation.Id);
        return order;
    }

    public OrderDto Create(CreateOrderRequest request)
    {
        var order = new OrderDto(nextId++, request.RestaurantId,
            request.Items.Sum(item => item.Quantity * 25m), "Received");
        Orders.Add(order);
        logger.LogInformation(
            "Order {OrderId} created with {ItemCount} line items and total {TotalEtb} ETB CorrelationId={CorrelationId}",
            order.Id, request.Items.Count, order.TotalEtb, correlation.Id);
        return order;
    }
}
