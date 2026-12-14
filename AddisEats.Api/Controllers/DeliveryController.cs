using AddisEats.Api.Options;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/delivery")]
public sealed class DeliveryController : ControllerBase
{
    private readonly DeliveryOptions _options;
    private readonly IRequestMarker _marker;

    public DeliveryController(
        IOptions<DeliveryOptions> options,
        IRequestMarker marker)
    {
        _options = options.Value;
        _marker = marker;
    }

    [HttpGet("options")]
    public IActionResult GetOptions()
    {
        return Ok(new
        {
            freeAboveEtb = _options.FreeAboveEtb,
            defaultFeeEtb = _options.DefaultFeeEtb,
            requestMarkerId = _marker.Id
        });
    }
}
