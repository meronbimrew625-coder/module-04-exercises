using AddisEats.Api.Entities;
namespace AddisEats.Api.Dtos;
public static class RestaurantMappingExtensions {
 public static RestaurantDto ToDto(this Restaurant r) => new(r.Id,r.Name,r.Area,r.Address,r.DeliveryFeeEtb);
}