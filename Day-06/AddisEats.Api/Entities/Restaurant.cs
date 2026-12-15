namespace AddisEats.Api.Entities;
public class Restaurant {
 public int Id {get;set;} public string Name {get;set;} = "";
 public string Area {get;set;} = ""; public string Address {get;set;} = "";
 public decimal DeliveryFeeEtb {get;set;} public string? OwnerPhone {get;set;}
 public decimal? CommissionRate {get;set;}
}