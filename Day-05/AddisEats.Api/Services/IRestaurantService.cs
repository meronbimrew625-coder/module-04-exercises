using AddisEats.Api.Entities;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    IReadOnlyList<Restaurant> Search(string? area, int page, int limit);
    Restaurant? GetById(int id);
    IReadOnlyList<MenuItem>? GetMenuByRestaurantId(int restaurantId);
}
