namespace AddisEats.Api.Entities;

public class Restaurant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal DeliveryFeeEtb { get; set; }
    public string OwnerPhone { get; set; } = string.Empty;
    public decimal CommissionRate { get; set; }
}
