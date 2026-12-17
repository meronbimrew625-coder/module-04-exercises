namespace AddisEats.Api.Services;

public sealed class CorrelationContext(IHttpContextAccessor accessor)
{
    public string Id => accessor.HttpContext?.TraceIdentifier ?? "no-http-context";
}
