using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/health")]
public sealed class HealthController : ControllerBase
{
    private readonly IClock _clock;
    private readonly IServiceProvider _services;
    private readonly IWebHostEnvironment _environment;

    public HealthController(
        IClock clock,
        IServiceProvider services,
        IWebHostEnvironment environment)
    {
        _clock = clock;
        _services = services;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var first = _services.GetRequiredService<IClock>();
        var second = _services.GetRequiredService<IClock>();

        return Ok(new
        {
            injectedUtc = _clock.UtcNow,
            firstResolvedUtc = first.UtcNow,
            secondResolvedUtc = second.UtcNow,
            environment = _environment.EnvironmentName
        });
    }
}
