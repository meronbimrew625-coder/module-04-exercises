namespace AddisEats.Api.Middleware;

public sealed class RequestBodyLimitMiddleware(RequestDelegate next)
{
    private const long MaxBytes = 2 * 1024 * 1024;

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.ContentLength is > MaxBytes)
        {
            context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Request body exceeds the 2 MB limit."
            });
            return;
        }

        await next(context);
    }
}
