namespace AddisEats.Api.Models;

public enum OrderStatus { Pending, Preparing, OutForDelivery, Delivered, Cancelled }

public sealed record OrderDto(int Id, int RestaurantId, decimal TotalEtb, OrderStatus Status);
public sealed record CreateOrderRequest(int RestaurantId, decimal TotalEtb);
