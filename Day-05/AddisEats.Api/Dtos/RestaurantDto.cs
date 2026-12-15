namespace AddisEats.Api.Dtos;

// OwnerPhone and CommissionRate are intentionally not exposed.
public record RestaurantDto(
    int Id,
    string Name,
    string Area,
    string Address,
    decimal DeliveryFeeEtb);
