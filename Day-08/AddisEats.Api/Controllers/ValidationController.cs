using AddisEats.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/validation")]
public sealed class ValidationController : ControllerBase
{
    [HttpPost("etb-amount")]
    public IActionResult ValidateAmount([FromBody] EtbAmountValidationDemo request) => Ok(new
    {
        accepted = true,
        amount = request.Amount
    });

    [HttpGet("phone-tests")]
    public IActionResult PhoneTests() => Ok(new[]
    {
        new { phone = "0912345678", expected = true },
        new { phone = "0712345678", expected = true },
        new { phone = "+251912345678", expected = true },
        new { phone = "+251712345678", expected = true },
        new { phone = "0612345678", expected = false },
        new { phone = "091234567", expected = false },
        new { phone = "+251612345678", expected = false },
        new { phone = "1234567890", expected = false }
    });
}
