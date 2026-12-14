using AddisEats.Api.Authentication;
using AddisEats.Api.Options;
using AddisEats.Api.Payments;
using AddisEats.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EXERCISE 3: Real clock implementation.
// EXERCISE 4: Replace this ONE line with one of the alternatives below,
// run two requests to /api/v1/health, and record the observed values.
// builder.Services.AddTransient<IClock, CapturedClock>();
// builder.Services.AddScoped<IClock, CapturedClock>();
// builder.Services.AddSingleton<IClock, CapturedClock>();
builder.Services.AddSingleton<IClock, SystemClock>();

// EXERCISE 5: Change exactly this ONE active registration line to CbeBirrProvider.
// builder.Services.AddSingleton<IPaymentProvider, CbeBirrProvider>();
builder.Services.AddSingleton<IPaymentProvider, TeleBirrProvider>();

// EXERCISE 6: Bind DeliveryOptions from appsettings.json.
builder.Services.Configure<DeliveryOptions>(
    builder.Configuration.GetSection("Delivery"));

// EXERCISE 7: Temporarily comment out the following AddScoped line,
// then request GET /api/v1/delivery/options to capture the exception.
// Restore the line after recording the exception.
builder.Services.AddScoped<IRequestMarker, RequestMarker>();

// EXERCISE 8: Demo header authentication for the protected endpoint.
builder.Services
    .AddAuthentication(DemoAuthenticationHandler.SchemeName)
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions,
        DemoAuthenticationHandler>(DemoAuthenticationHandler.SchemeName, _ => { });
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// EXERCISE 8: Correct order is Authentication first, then Authorization.
// Swap these two lines to observe the incorrect behavior, then restore.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
