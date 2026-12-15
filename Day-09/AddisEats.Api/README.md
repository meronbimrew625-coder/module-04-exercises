# Day 60 — Middleware and Filters

.NET 8 practice project for the eight middleware/filter exercises. Run from this folder:

```powershell
dotnet restore
dotnet run
```

Swagger: http://localhost:5080/swagger

## Exercise 1 — Correlation ID

`CorrelationIdMiddleware` accepts `X-Correlation-Id`; if absent/blank it generates a GUID. It assigns `HttpContext.TraceIdentifier` and writes the same value to the response header. Try the first two requests in `AddisEats.Api.http`.

## Exercise 2 — Request timing

`RequestTimingMiddleware` measures the complete downstream request with `Stopwatch`, then logs method, path, final status, elapsed milliseconds, and `TraceIdentifier`. It uses Warning only when elapsed time is greater than 1000 ms; otherwise Information.

## Exercise 3 — Registration order

The correlation middleware is first, so it establishes the trace identifier before timing begins. Timing is second and wraps the rest of the pipeline, so it can log the final status. Confirm a line similar to:

```text
HTTP GET /diagnostics/scoped-hit responded 200 in 12.3 ms CorrelationId=exercise-60-manual-001
```

The elapsed value will vary. The important check is that the supplied ID is present in the same timing log line.

## Exercise 4 — API-key middleware on an /admin branch

`app.Map("/admin", ...)` creates a branch. `ApiKeyMiddleware` runs only in that branch and returns 401 without calling the next delegate if `X-API-Key` is absent or wrong. The development key is in `appsettings.json`; replace it locally and do not commit a real secret. Other routes do not require this key.

## Exercise 5 — Scoped service and concurrency

`RequestScopedProbe` is registered as scoped and exposes a GUID instance ID. The working middleware injects it into `InvokeAsync`, so the dependency is resolved from each request's scope.

### Deliberately unsafe constructor-injection experiment

1. Make a scratch branch before editing:

```powershell
git switch -c day60-ex5-constructor-injection
```

2. In `Program.cs`, temporarily replace:

```csharp
app.UseMiddleware<GoodScopedProbeMiddleware>();
```

with:

```csharp
app.UseMiddleware<BadConstructorScopedProbeMiddleware>();
```

3. Run the app and request `/diagnostics/scoped-hit` from two terminals at nearly the same time. In Development, scope validation may reject this at startup because a scoped service is being resolved from the root provider. If scope validation is disabled, convention middleware is constructed once and captures one instance; the response header can therefore be the same across requests. Record the exact behavior and exception from your own run below.
4. Stop the app, restore `GoodScopedProbeMiddleware`, and repeat the two-terminal requests. The `X-Probe-Instance` response header should differ between independent requests.
5. Return to the main working branch when the experiment is complete:

```powershell
git switch main
```

**My observed constructor-injection result:** _Run the experiment and paste the exact startup error or the two response header values here. Do not invent a result._

**My observed InvokeAsync result:** _Run two requests and record both `X-Probe-Instance` values here._

The constructor-injected version is intentionally unsafe and is not registered in the normal pipeline.

## Exercise 6 — Authentication/authorization order

The normal pipeline uses `UseAuthentication()` before `UseAuthorization()`. The demo scheme accepts `X-Demo-User`; `/diagnostics/protected` has `[Authorize]`. Test without and with the header using the HTTP file.

For the required scratch-branch experiment:

```powershell
git switch -c day60-ex6-auth-order
```

Temporarily swap the two middleware calls in `Program.cs`, run the app, and call `/diagnostics/protected` both with and without `X-Demo-User`. Record the exact HTTP status/body and console logs from your run below. ASP.NET Core authorization can invoke authentication as part of policy evaluation, so do not assume the reversed order must produce a particular response; document what this configured scheme/framework version actually does.

**Reversed-order response without X-Demo-User:** _Paste exact status and body._

**Reversed-order response with X-Demo-User:** _Paste exact status and body._

**Relevant log output:** _Paste exact log lines._

Restore the correct order and return to `main` before continuing.

## Exercise 7 — Audit action filter

`AuditActionFilter` logs the action descriptor and the action's bound argument dictionary. It is applied to `POST /diagnostics/audit` using `ServiceFilter`. Middleware cannot do this at the same point because MVC action arguments are model-bound inside the MVC action-invocation pipeline, which runs after middleware has passed the request to MVC.

## Exercise 8 — Final pipeline, line by line

The final `Program.cs` pipeline is:

1. `UseMiddleware<CorrelationIdMiddleware>()` — first, so all downstream work has a correlation identifier.
2. `UseMiddleware<RequestTimingMiddleware>()` — wraps downstream execution and records the final response status and duration.
3. Swagger in Development — exposes API documentation only in the development environment.
4. `UseHttpsRedirection()` — redirects HTTP requests to HTTPS when an HTTPS endpoint is configured.
5. `Map("/admin", ...)` — creates an isolated admin branch; its API-key check does not affect other paths.
6. `UseAuthentication()` — establishes `HttpContext.User` from the configured authentication scheme.
7. `UseAuthorization()` — evaluates endpoint authorization after authentication has run.
8. `UseMiddleware<GoodScopedProbeMiddleware>()` — demonstrates safe per-request scoped-service injection through `InvokeAsync`.
9. `MapControllers()` — maps controller endpoints after the cross-cutting middleware is configured.

## Suggested commit plan — one commit per exercise

Commit only the relevant Day-09 project files for each exercise. Do not stage unrelated `AddisEats.Api/` files at the repository root.

Example commit messages:
- `Day 60 Exercise 1: Add correlation ID middleware`
- `Day 60 Exercise 2: Add request timing middleware`
- `Day 60 Exercise 3: Register middleware pipeline`
- `Day 60 Exercise 4: Protect admin branch with API key`
- `Day 60 Exercise 5: Compare scoped middleware injection`
- `Day 60 Exercise 6: Verify authentication authorization order`
- `Day 60 Exercise 7: Add audit action filter`
- `Day 60 Exercise 8: Document final middleware pipeline`

The code files are supplied together as a practice scaffold. To satisfy the one-commit-each requirement, make and commit each exercise's incremental changes in sequence, or ask your instructor whether eight commits containing the appropriate staged changes are required.
