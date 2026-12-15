using AddisEats.Api.Filters;
using AddisEats.Api.Middleware;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Exercise 5: one scoped instance per HTTP request.
builder.Services.AddScoped<RequestScopedProbe>();

// Exercise 6: a small demo authentication scheme for the protected endpoint.
builder.Services.AddAuthentication("Demo")
    .AddScheme<AuthenticationSchemeOptions, DemoAuthenticationHandler>("Demo", _ => { });
builder.Services.AddAuthorization();

builder.Services.AddScoped<AuditActionFilter>();

var app = builder.Build();

// 1. Correlation ID runs early so every later log can include it.
app.UseMiddleware<CorrelationIdMiddleware>();

// 2. Request timing wraps the rest of the pipeline and logs the final status.
app.UseMiddleware<RequestTimingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 4. Only /admin is protected by this API-key branch.
// Set AdminApiKey in configuration/environment to enable a real key.
app.Map("/admin", admin =>
{
    admin.UseMiddleware<ApiKeyMiddleware>();
    admin.Run(async context =>
    {
        await context.Response.WriteAsJsonAsync(new { message = "Admin branch authorized." });
    });
});

// 3/6. Authentication must establish the user before authorization evaluates policies.
app.UseAuthentication();
app.UseAuthorization();

// Exercise 5: GOOD version - scoped service is resolved per request in InvokeAsync.
// To run the intentionally unsafe constructor-injection experiment, see README.
app.UseMiddleware<GoodScopedProbeMiddleware>();

app.MapControllers();

app.Run();

public partial class Program { }
