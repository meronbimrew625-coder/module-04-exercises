namespace AddisEats.Api.Models;
public sealed record OrderDto(int Id, int RestaurantId, decimal TotalEtb, string Status);
