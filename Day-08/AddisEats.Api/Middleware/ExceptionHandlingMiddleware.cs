using System.Text.Json;
using AddisEats.Api.Results;

namespace AddisEats.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            var traceId = context.TraceIdentifier;
            _logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", traceId);

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            var body = new
            {
                code = ErrorCatalogue.UnexpectedError.Code,
                message = ErrorCatalogue.UnexpectedError.Message,
                traceId
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(body));
        }
    }
}
