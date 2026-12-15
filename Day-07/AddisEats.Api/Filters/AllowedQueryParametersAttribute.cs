using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.Filters;

/// <summary>
/// Rejects query-string keys that are not explicitly allowed by the endpoint.
/// Query parameter names are compared case-insensitively.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class AllowedQueryParametersAttribute : ActionFilterAttribute
{
    private readonly HashSet<string> _allowed;

    public AllowedQueryParametersAttribute(params string[] allowed)
    {
        _allowed = new HashSet<string>(allowed, StringComparer.OrdinalIgnoreCase);
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var unknown = context.HttpContext.Request.Query.Keys
            .Where(key => !_allowed.Contains(key))
            .ToArray();

        if (unknown.Length == 0) return;

        var errors = unknown.ToDictionary(
            key => key,
            _ => new[] { "This query parameter is not supported by this endpoint." });

        context.Result = new BadRequestObjectResult(new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Unknown query parameter",
            Detail = "Remove unsupported query parameters and try again."
        });
    }
}
