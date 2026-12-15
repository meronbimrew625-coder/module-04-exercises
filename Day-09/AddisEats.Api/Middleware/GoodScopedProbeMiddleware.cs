using AddisEats.Api.Services;

namespace AddisEats.Api.Middleware;

public sealed class GoodScopedProbeMiddleware
{
    private readonly RequestDelegate _next;

    public GoodScopedProbeMiddleware(RequestDelegate next) => _next = next;

    // InvokeAsync parameters are resolved from the current request scope.
    public async Task InvokeAsync(HttpContext context, RequestScopedProbe probe)
    {
        context.Response.Headers["X-Probe-Instance"] = probe.InstanceId;
        await _next(context);
    }
}
