namespace AddisEats.Api.Middleware;

public sealed class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var expected = _configuration["AdminApiKey"];
        var supplied = context.Request.Headers["X-API-Key"].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(expected) ||
            !string.Equals(supplied, expected, StringComparison.Ordinal))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "A valid X-API-Key header is required for this admin endpoint."
            });
            return;
        }

        await _next(context);
    }
}
