using AddisEats.Api.Entities;

namespace AddisEats.Api.Dtos;

public static class RestaurantMappingExtensions
{
    public static RestaurantDto ToDto(this Restaurant restaurant) =>
        new(restaurant.Id, restaurant.Name, restaurant.Area,
            restaurant.Address, restaurant.DeliveryFeeEtb);
}
