namespace AddisEats.Api.Payments;

public interface IPaymentProvider
{
    string Name { get; }
    string Pay(decimal amountEtb);
}
