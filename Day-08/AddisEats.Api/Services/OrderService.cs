using AddisEats.Api.Models;
using AddisEats.Api.Results;

namespace AddisEats.Api.Services;

public sealed class OrderService : IOrderService
{
    // Server-owned menu prices. The client submits item IDs and quantities only.
    private static readonly Dictionary<int, (string Name, decimal Price)> MenuItems = new()
    {
        [1] = ("Doro Wat", 180m),
        [2] = ("Tibs", 240m),
        [3] = ("Shiro", 95m),
        [4] = ("Injera", 25m)
    };

    private static readonly List<Order> Orders = [];
    private static int _nextId = 1000;

    public Result<Order> Place(PlaceOrderRequest request)
    {
        if (request.RestaurantId != 1)
            return Result<Order>.Failure(ErrorCatalogue.RestaurantNotFound);

        if (string.IsNullOrWhiteSpace(request.CustomerName) || request.Items.Count == 0)
            return Result<Order>.Failure(ErrorCatalogue.InvalidOrder);

        decimal total = 0m;
        foreach (var item in request.Items)
        {
            if (!MenuItems.TryGetValue(item.MenuItemId, out var menuItem))
                return Result<Order>.Failure(ErrorCatalogue.MenuItemNotFound);

            total += menuItem.Price * item.Quantity;
        }

        // Exercise 6: never accept totalEtb from the request; compute it from server menu prices.
        if (total < 50m)
            return Result<Order>.Failure(ErrorCatalogue.OrderTotalTooLow);

        var order = new Order(
            ++_nextId,
            request.RestaurantId,
            request.CustomerName,
            request.CustomerPhone,
            total,
            OrderStatus.Pending,
            DateTime.UtcNow);

        Orders.Add(order);
        return Result<Order>.Success(order);
    }

    public Order? GetById(int id) => Orders.FirstOrDefault(order => order.Id == id);
}
