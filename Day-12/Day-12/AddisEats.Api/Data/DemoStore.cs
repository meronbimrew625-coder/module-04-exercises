using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Data;

public sealed class DemoStore
{
    private readonly List<User> _users = [];
    private readonly List<Order> _orders = [];
    private readonly List<string> _menus = ["Doro Wat", "Shiro", "Tibs"];
    private readonly IPasswordHasher<User> _hasher;

    public DemoStore(IPasswordHasher<User> hasher)
    {
        _hasher = hasher;
        AddUser("customer-1", "+251911111111", "Customer123!", "Customer");
        AddUser("customer-2", "+251922222222", "Customer123!", "Customer");
        AddUser("restaurant-1", "+251933333333", "Restaurant123!", "Restaurant",
            restaurantId: "restaurant-1", verified: true);
        AddUser("restaurant-2", "+251944444444", "Restaurant123!", "Restaurant",
            restaurantId: "restaurant-2", verified: false);
        AddUser("courier-1", "+251955555555", "Courier123!", "Courier");

        _orders.Add(new Order { Id = "order-100", CustomerId = "customer-1", RestaurantId = "restaurant-1", Description = "Doro Wat and Injera", TotalEtb = 450 });
        _orders.Add(new Order { Id = "order-200", CustomerId = "customer-2", RestaurantId = "restaurant-2", Description = "Shiro and Injera", TotalEtb = 180 });
    }

    private void AddUser(string id, string mobile, string password, string role,
        string? restaurantId = null, bool verified = false)
    {
        var user = new User
        {
            Id = id,
            MobileNumber = mobile,
            PasswordHash = "",
            Role = role,
            RestaurantId = restaurantId,
            RestaurantVerified = verified
        };
        user.PasswordHash = _hasher.HashPassword(user, password);
        _users.Add(user);
    }

    public User? FindUser(string mobile) => _users.SingleOrDefault(u => u.MobileNumber == mobile);
    public User? FindUserById(string id) => _users.SingleOrDefault(u => u.Id == id);
    public IReadOnlyList<Order> Orders => _orders;
    public Order? FindOrder(string id) => _orders.SingleOrDefault(o => o.Id == id);
    public IReadOnlyList<string> Menus => _menus;
    public void AddMenu(string name) => _menus.Add(name);
}
