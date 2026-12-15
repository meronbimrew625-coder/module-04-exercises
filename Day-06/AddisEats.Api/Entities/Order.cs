namespace AddisEats.Api.Entities;
public enum OrderStatus { Pending, Accepted, Preparing, Delivered, Cancelled }
public class Order {
 public int Id {get;set;} public int RestaurantId {get;set;}
 public string CustomerName {get;set;} = "";
 public OrderStatus Status {get;set;} = OrderStatus.Pending;
 public string? DeliveryNote {get;set;}
}