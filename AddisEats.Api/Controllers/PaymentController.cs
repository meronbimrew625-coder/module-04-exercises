using AddisEats.Api.Payments;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/payment")]
public sealed class PaymentController : ControllerBase
{
    private readonly IPaymentProvider _provider;

    public PaymentController(IPaymentProvider provider)
    {
        _provider = provider;
    }

    [HttpGet]
    public IActionResult Get([FromQuery] decimal amountEtb = 100m)
    {
        return Ok(new
        {
            provider = _provider.Name,
            result = _provider.Pay(amountEtb)
        });
    }
}
