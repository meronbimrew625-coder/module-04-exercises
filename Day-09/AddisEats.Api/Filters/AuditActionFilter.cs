using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.Filters;

public sealed class AuditActionFilter : IAsyncActionFilter
{
    private readonly ILogger<AuditActionFilter> _logger;

    public AuditActionFilter(ILogger<AuditActionFilter> logger) => _logger = logger;

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var arguments = string.Join(", ", context.ActionArguments.Select(
            pair => $"{pair.Key}={System.Text.Json.JsonSerializer.Serialize(pair.Value)}"));

        _logger.LogInformation("AUDIT Action={ActionName} Arguments=[{Arguments}]",
            context.ActionDescriptor.DisplayName, arguments);

        await next();
    }
}
