# Day 61 — Logging and OpenAPI

.NET 8 capstone learning scaffold. Run with `dotnet restore` then `dotnet run --urls http://localhost:5080`. Swagger: http://localhost:5080/swagger.

## Eight exercises — one commit each

1. **Structured logging:** service calls use message templates and named placeholders. Search all service logger calls for `$` interpolation or string concatenation.
2. **Log levels:** `AddisEats.Api` is Debug; `Microsoft` and `Microsoft.EntityFrameworkCore` are Warning. Compare log-line counts for the same request:
   - Before:
   - After:
   - Difference:
3. **Correlation ID:** send the first request in `AddisEats.Api.http` with `day61-demo-correlation-001`. Record the OrderService log line:
   - Observed line:
   - Explanation: middleware sets `HttpContext.TraceIdentifier`; the scoped `CorrelationContext` reads it and OrderService logs it as a structured property.
4. **Personal-data audit:** inspect about one hour of your own logs. Never paste raw personal data, passwords, API keys, bearer tokens, cookies, or session IDs into this README or Git. Record categories and remediation only.

   | Data category | Where found | Fix applied | Rechecked? |
   |---|---|---|---|
   | | | | |

   Check for names, phone numbers, email addresses, precise addresses, payment details, passwords, API keys, tokens, cookies, session IDs, and identifiers that could enable impersonation. Remove/redact sensitive values; do not log request bodies or headers wholesale. If nothing sensitive appears, state that honestly.
5. **Response types:** declare every status code each action can return, with the correct response body type. Update attributes if you add more action branches.
6. **XML docs:** XML documentation is enabled and warning 1591 is suppressed. Order endpoints have summaries/response tags; request properties have XML examples.
7. **Swagger grouping:** controllers are tagged and OpenAPI has title/version/description. Save screenshot to `docs/swagger-grouped.png`.
8. **OpenAPI + Postman:** while the app is running, export the document:

   ```powershell
   New-Item -ItemType Directory -Force docs
   Invoke-WebRequest -Uri "http://localhost:5080/swagger/v1/swagger.json" -OutFile "docs/openapi.json"
   ```

   Import `docs/openapi.json` in Postman. Record failed endpoints and why:
   - Failed endpoint:
   - Status/response:
   - Reason:
   - Fix or explanation:

## Suggested commit messages

```text
Day 61 Exercise 1: Use structured logging templates
Day 61 Exercise 2: Configure application log levels
Day 61 Exercise 3: Propagate correlation ID into services
Day 61 Exercise 4: Audit and remediate sensitive logging
Day 61 Exercise 5: Document action response types
Day 61 Exercise 6: Add XML API documentation
Day 61 Exercise 7: Group Swagger endpoints
Day 61 Exercise 8: Export and commit OpenAPI document
```

**Note:** this is an in-memory demo scaffold with sample data/pricing. Merge the patterns into your existing capstone logic as needed. Do not commit real personal data or secrets.
