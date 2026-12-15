namespace AddisEats.Api.Entities;

public record MenuItem(int Id, int RestaurantId, string Name, decimal PriceEtb);
