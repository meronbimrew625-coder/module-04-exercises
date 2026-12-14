namespace AddisEats.Api.Payments;

public sealed class CbeBirrProvider : IPaymentProvider
{
    public string Name => "CBE Birr";

    public string Pay(decimal amountEtb) =>
        $"Payment of {amountEtb:F2} ETB processed by CBE Birr.";
}
