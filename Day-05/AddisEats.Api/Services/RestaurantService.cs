using AddisEats.Api.Entities;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private readonly List<Restaurant> _restaurants =
    [
        new() { Id = 1, Name = "Bole Addis Kitchen", Area = "Bole", Address = "Bole Road, near Edna Mall", DeliveryFeeEtb = 25m, OwnerPhone = "0911000001", CommissionRate = 0.12m },
        new() { Id = 2, Name = "Yod Abyssinia", Area = "Bole", Address = "Bole Atlas", DeliveryFeeEtb = 30m, OwnerPhone = "0911000002", CommissionRate = 0.14m },
        new() { Id = 3, Name = "Muna's Cafe", Area = "Bole", Address = "Bole Medhanialem", DeliveryFeeEtb = 20m, OwnerPhone = "0911000003", CommissionRate = 0.10m },
        new() { Id = 4, Name = "Savor Bole", Area = "Bole", Address = "Bole Friendship area", DeliveryFeeEtb = 35m, OwnerPhone = "0911000004", CommissionRate = 0.13m },
        new() { Id = 5, Name = "Kazanchis Corner", Area = "Kazanchis", Address = "Near ECA", DeliveryFeeEtb = 25m, OwnerPhone = "0911000005", CommissionRate = 0.11m },
        new() { Id = 6, Name = "Habesha Table", Area = "Kazanchis", Address = "Kazanchis main road", DeliveryFeeEtb = 40m, OwnerPhone = "0911000006", CommissionRate = 0.15m },
        new() { Id = 7, Name = "Piazza Pasta House", Area = "Piazza", Address = "Churchill Avenue", DeliveryFeeEtb = 30m, OwnerPhone = "0911000007", CommissionRate = 0.12m },
        new() { Id = 8, Name = "Taitu Traditional", Area = "Piazza", Address = "Near Taitu Hotel", DeliveryFeeEtb = 45m, OwnerPhone = "0911000008", CommissionRate = 0.16m },
        new() { Id = 9, Name = "Abesha Delight", Area = "Piazza", Address = "Central Piazza", DeliveryFeeEtb = 25m, OwnerPhone = "0911000009", CommissionRate = 0.10m },
        new() { Id = 10, Name = "CMC Family Restaurant", Area = "CMC", Address = "CMC main square", DeliveryFeeEtb = 35m, OwnerPhone = "0911000010", CommissionRate = 0.13m },
        new() { Id = 11, Name = "Green Fork CMC", Area = "CMC", Address = "CMC residential area", DeliveryFeeEtb = 50m, OwnerPhone = "0911000011", CommissionRate = 0.17m },
        new() { Id = 12, Name = "Lomi Cafe", Area = "CMC", Address = "CMC, Addis Ababa", DeliveryFeeEtb = 20m, OwnerPhone = "0911000012", CommissionRate = 0.11m }
    ];

    private readonly List<MenuItem> _menuItems =
    [
        new(1, 1, "Doro Wot", 280m),
        new(2, 1, "Shiro", 160m),
        new(3, 2, "Mixed Tibs", 320m),
        new(4, 3, "Macchiato", 55m),
        new(5, 5, "Vegetable Pasta", 190m),
        new(6, 7, "Piazza Special Pizza", 350m),
        new(7, 8, "Kitfo", 390m),
        new(8, 10, "Grilled Chicken", 300m),
        new(9, 12, "Fresh Juice", 85m)
    ];

    public IReadOnlyList<Restaurant> Search(string? area, int page, int limit)
    {
        IEnumerable<Restaurant> query = _restaurants;
        if (!string.IsNullOrWhiteSpace(area))
            query = query.Where(r => r.Area.Equals(area.Trim(), StringComparison.OrdinalIgnoreCase));

        return query.OrderBy(r => r.Id)
                    .Skip((page - 1) * limit)
                    .Take(limit)
                    .ToList();
    }

    public Restaurant? GetById(int id) =>
        _restaurants.FirstOrDefault(r => r.Id == id);

    public IReadOnlyList<MenuItem>? GetMenuByRestaurantId(int restaurantId)
    {
        if (GetById(restaurantId) is null)
            return null;

        return _menuItems.Where(m => m.RestaurantId == restaurantId).ToList();
    }
}
