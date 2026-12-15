using AddisEats.Api.Services;

namespace AddisEats.Api.Middleware;

// INTENTIONALLY UNSAFE teaching example. Do not register in production.
// Convention middleware is constructed once, so this scoped dependency is captured
// outside the intended per-request scope (or startup scope validation rejects it).
public sealed class BadConstructorScopedProbeMiddleware
{
    private readonly RequestDelegate _next;
    private readonly RequestScopedProbe _probe;

    public BadConstructorScopedProbeMiddleware(RequestDelegate next, RequestScopedProbe probe)
    {
        _next = next;
        _probe = probe;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers["X-Probe-Instance"] = _probe.InstanceId;
        await _next(context);
    }
}
