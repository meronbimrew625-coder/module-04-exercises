# AddisEats.Api — Day 55

## Run the API

From this project folder, use PowerShell:

```powershell
dotnet restore
dotnet run --launch-profile http
```

Swagger URL: http://localhost:5080/swagger

Open the URL while the app is running. Confirm the Swagger page loads, then keep this URL in the README.

## Exercise 1 — Scaffold and Swagger

This project is organized as an ASP.NET Core controller-based Web API and contains no WeatherForecast sample. To reproduce the scaffold command in a new empty folder, run:

```powershell
dotnet new webapi --use-controllers
```

The project supplied here is a ready-to-run controller-based implementation for the remaining exercises.

## Exercise 2 — Health endpoint

GET `http://localhost:5080/api/v1/health`

The response includes the UTC time and the environment name obtained from `app.Environment` through `IWebHostEnvironment`.

## Exercise 3 — IClock

`IClock` is implemented by `SystemClock`, which returns `DateTime.UtcNow`. The active registration in `Program.cs` is:

```csharp
builder.Services.AddSingleton<IClock, SystemClock>();
```

## Exercise 4 — Lifetime experiment (important)

In `Program.cs`, use exactly ONE of these registrations at a time:

```csharp
builder.Services.AddTransient<IClock, CapturedClock>();
// builder.Services.AddScoped<IClock, CapturedClock>();
// builder.Services.AddSingleton<IClock, CapturedClock>();
```

Comment out the active `SystemClock` registration while testing. Start the API and call `/api/v1/health` twice, separately, for each lifetime. Compare `injectedUtc`, `firstResolvedUtc`, and `secondResolvedUtc` in each response.

Record your actual observations here:

- Transient: [write what changed within one request and between two requests]
- Scoped: [write what stayed the same within one request and what changed between requests]
- Singleton: [write what stayed the same across both requests]

Two-sentence explanation:
[Sentence 1: explain transient versus scoped.]
[Sentence 2: explain singleton.]

Expected behavior: transient creates a new instance for each resolution; scoped reuses one instance within a request but creates another for the next request; singleton reuses the same instance for the application's lifetime. `CapturedClock` captures its timestamp when the instance is constructed.

After the experiment, restore `SystemClock` as the active registration.

## Exercise 5 — Second payment provider (important)

Both implementations are in `Payments/`. In `Program.cs`, switch providers by changing exactly one active registration line:

```csharp
builder.Services.AddSingleton<IPaymentProvider, TeleBirrProvider>();
```

to:

```csharp
builder.Services.AddSingleton<IPaymentProvider, CbeBirrProvider>();
```

Do not edit `PaymentController.cs`. Confirm the result at:

`http://localhost:5080/api/v1/payment?amountEtb=250`

Record: [write which provider name the endpoint returned and confirm the controller did not change.]

## Exercise 6 — DeliveryOptions

The `Delivery` section in `appsettings.json` is bound to `DeliveryOptions`. Check:

`http://localhost:5080/api/v1/delivery/options`

The response includes `FreeAboveEtb` and `DefaultFeeEtb`.

## Exercise 7 — Missing AddScoped registration

1. Stop the API.
2. In `Program.cs`, comment out `builder.Services.AddScoped<IRequestMarker, RequestMarker>();`.
3. Start the API again.
4. Request `http://localhost:5080/api/v1/delivery/options`.
5. Copy the full exception message from the terminal.
6. Restore the AddScoped registration and restart the API.

Full exception message:
[Paste your actual terminal exception here.]

One-line interpretation:
[Name the unregistered service the exception said could not be resolved.]

The expected exception is an `InvalidOperationException` indicating that `IRequestMarker` cannot be resolved while activating `DeliveryController`. Copy the exact message from your own run.

## Exercise 8 — Authentication middleware order

The protected endpoint is:

`http://localhost:5080/api/v1/secure`

With the correct order (`UseAuthentication()` before `UseAuthorization()`), send the request with header:

`X-Demo-User: Meron`

For example, in PowerShell:

```powershell
Invoke-RestMethod -Uri "http://localhost:5080/api/v1/secure" -Headers @{"X-Demo-User"="Meron"}
```

Stop the app, swap the two middleware calls so `UseAuthorization()` comes first, restart, and repeat the request. Record what happened. Then restore the correct order.

Observation:
[Write the status/result you actually observed with the incorrect order.]

One-line explanation:
[Explain that authentication must establish the user identity before authorization evaluates access.]

Note: The header authentication handler is only a learning demonstration, not production authentication.

## Git commits

The assignment asks for separate commits. From the root of your existing `module-04-day03-exercise` repository, stage and commit each exercise separately. Do not create a new repository.

Suggested sequence (run one group at a time):

1. `git add AddisEats.Api/AddisEats.Api.csproj AddisEats.Api/Program.cs AddisEats.Api/appsettings.json AddisEats.Api/appsettings.Development.json AddisEats.Api/Properties/launchSettings.json AddisEats.Api/.gitignore`
   `git commit -m "Day 55 Exercise 1: Scaffold API"`

2. `git add AddisEats.Api/Controllers/HealthController.cs`
   `git commit -m "Day 55 Exercise 2: Add health endpoint"`

3. `git add AddisEats.Api/Services/IClock.cs AddisEats.Api/Services/SystemClock.cs`
   `git commit -m "Day 55 Exercise 3: Add clock service"`

4. `git add AddisEats.Api/Services/CapturedClock.cs`
   `git commit -m "Day 55 Exercise 4: Test service lifetimes"`

5. `git add AddisEats.Api/Payments`
   `git add AddisEats.Api/Controllers/PaymentController.cs`
   `git commit -m "Day 55 Exercise 5: Add CBE Birr provider"`

6. `git add AddisEats.Api/Options/DeliveryOptions.cs AddisEats.Api/Controllers/DeliveryController.cs AddisEats.Api/Services/IRequestMarker.cs AddisEats.Api/Services/RequestMarker.cs`
   `git commit -m "Day 55 Exercise 6: Bind delivery options"`

7. `git add AddisEats.Api/README.md`
   `git commit -m "Day 55 Exercise 7: Document missing service experiment"`

8. `git add AddisEats.Api/Authentication/DemoAuthenticationHandler.cs AddisEats.Api/Controllers/SecureController.cs`
   `git commit -m "Day 55 Exercise 8: Test authentication middleware order"`

After all eight commits, run `git status`, then `git push`. These commits group the files by exercise; your README should contain the actual experiment observations before the final README commit is made.
