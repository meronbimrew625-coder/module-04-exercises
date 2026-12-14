namespace AddisEats.Api.Payments;

public sealed class TeleBirrProvider : IPaymentProvider
{
    public string Name => "TeleBirr";

    public string Pay(decimal amountEtb) =>
        $"Payment of {amountEtb:F2} ETB processed by TeleBirr.";
}
