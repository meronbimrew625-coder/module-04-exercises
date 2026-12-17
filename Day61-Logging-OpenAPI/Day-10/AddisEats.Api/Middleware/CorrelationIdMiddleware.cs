namespace AddisEats.Api.Middleware;

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        const string headerName = "X-Correlation-Id";
        var id = context.Request.Headers.TryGetValue(headerName, out var supplied)
            && !string.IsNullOrWhiteSpace(supplied)
                ? supplied.ToString()
                : Guid.NewGuid().ToString("N");
        context.TraceIdentifier = id;
        context.Response.Headers[headerName] = id;
        await next(context);
    }
}
