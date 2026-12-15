using AddisEats.Api.Filters;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("diagnostics")]
public sealed class DiagnosticsController : ControllerBase
{
    [HttpGet("scoped-hit")]
    public IActionResult ScopedHit([FromServices] RequestScopedProbe probe)
        => Ok(new { message = "Request reached the endpoint.", endpointScopedInstance = probe.InstanceId });

    [Authorize]
    [HttpGet("protected")]
    public IActionResult Protected()
        => Ok(new { message = "You are authenticated.", user = User.Identity?.Name });

    [ServiceFilter(typeof(AuditActionFilter))]
    [HttpPost("audit")]
    public IActionResult Audit([FromBody] AuditRequest request)
        => Ok(new { accepted = true, request.Note, request.Count });
}

public sealed record AuditRequest(string Note, int Count);
