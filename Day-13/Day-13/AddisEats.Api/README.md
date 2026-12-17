# Day 13 — Security hardening

.NET 8 security-hardening exercise scaffold. It uses in-memory demo data and is not production-ready.

Run:

```powershell
dotnet restore
dotnet user-secrets set "Jwt:SigningKey" "REPLACE-WITH-A-LONG-RANDOM-SECRET-AT-LEAST-32-BYTES"
dotnet run --urls http://localhost:5080
```

Swagger: `http://localhost:5080/swagger`

## 1. Threat model — answer before changing code

Write answers for your own real endpoints. Do not skip endpoints that are already protected correctly.

1. **Assets:** What valuable data or operations does each endpoint expose (accounts, credentials, customer addresses, orders, menu/prices, admin actions)?
2. **Actors:** Who can call it (anonymous visitor, customer, restaurant, courier, administrator, compromised account, automated bot)?
3. **Trust boundaries:** Which values come from the client, token, configuration, database, or external services? Which must never be trusted from request JSON?
4. **Threats:** Could a caller escalate roles, read another customer's order, manipulate price/owner IDs, brute-force login, exhaust resources, or exploit permissive CORS?
5. **Existing controls and gaps:** What authentication, authorization, validation, limits, logging, and headers already apply? What is missing?
6. **Impact and treatment:** What happens if the threat succeeds, how likely is it, and what control/test will reduce the risk?

Record endpoint-specific answers below before implementation:

| Endpoint | Asset / actor | Trust boundary and threat | Existing control | Gap / planned mitigation |
|---|---|---|---|---|
| POST /api/v1/auth/register | Fill in | Fill in | Fill in | Fill in |
| POST /api/v1/auth/login | Fill in | Fill in | Fill in | Fill in |
| POST /api/v1/orders | Fill in | Fill in | Fill in | Fill in |
| GET /api/v1/orders | Fill in | Fill in | Fill in | Fill in |

Add every endpoint in your capstone. Save your initial assessment before modifying code.

## 2. Mass-assignment / role escalation

The registration request DTO intentionally has no `Role` property. Every successful registration is assigned `Customer` on the server.

Test the old implementation (or use your earlier commit) with:

```json
{
  "mobileNumber": "+251911234567",
  "password": "ExamplePassword123!",
  "role": "Restaurant"
}
```

Record the old response and whether a privileged role was assigned. Then test the DTO-based implementation and record the after response. The expected result is that the response role is `Customer`; the client-supplied role is ignored because it is not part of the request DTO.

## 3. Client-controlled order fields

Send a request containing both `totalEtb` and `customerId`:

```json
{
  "restaurantId": "restaurant-1",
  "customerId": "someone-elses-id",
  "totalEtb": 1,
  "items": [{ "menuItemId": "item-1", "quantity": 1 }]
}
```

Record what your API does with each extra property. In this scaffold, unknown JSON properties are ignored by default. `customerId` is taken from the authenticated token and no client-supplied total is accepted. In a real API, calculate prices from trusted server-side menu data.

## 4. CORS

`AllowAnyOrigin` is not used. Allowed origins are read from `Cors:AllowedOrigins` in appsettings.json. Replace the sample localhost origins with the exact origin(s) used by your Module 3 frontend (scheme, host, and port must match). Test browser preflight and a real frontend request; record the origin and result.

## 5. Security headers

`SecurityHeadersMiddleware` sets:
- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: DENY`
- `Referrer-Policy: no-referrer`
- `Content-Security-Policy: default-src 'self'; frame-ancestors 'none'`

It removes the `Server` response header. Open browser DevTools → Network → select an API response → Headers and capture a screenshot showing all four headers. Add the screenshot to your submission; do not claim it is captured until you take it.

## 6. Request and collection limits

Kestrel is configured for a 2 MB request body, and middleware returns 413 when a known Content-Length exceeds 2 MB. `PlaceOrderRequest.Items` has `MaxLength(20)`; strings and quantities have validation limits. `PagedRequest.PageSize` is validated and clamped to 1–100.

Audit every DTO in your actual capstone and add appropriate `MaxLength` to every collection. For chunked requests without Content-Length, retain server-level request body limits. Send a 10 MB request and record the actual status/body (expected 413).

## 7. JWT signing key in user secrets

The signing key is absent from appsettings.json. Run:

```powershell
dotnet user-secrets set "Jwt:SigningKey" "REPLACE-WITH-A-LONG-RANDOM-SECRET-AT-LEAST-32-BYTES"
dotnet user-secrets list
```

Then start the app and confirm it starts. Never commit the real signing key. `appsettings.json` contains only issuer and audience.

## 8. Rate limits

Auth register/login: 5 requests per minute per remote IP.
Order creation: 10 requests per minute per remote IP.
Rejected requests return 429 and a `Retry-After` header. Exceed each limit and record the actual response status, header value, and body. The counters are in-memory and reset with the process.

## Suggested one-commit-per-exercise sequence

Make a commit after each exercise is completed and tested, rather than treating this completed scaffold as eight historical commits:

1. `Day 13 Exercise 1: Document endpoint threat model`
2. `Day 13 Exercise 2: Prevent role mass assignment`
3. `Day 13 Exercise 3: Ignore client-controlled order fields`
4. `Day 13 Exercise 4: Restrict CORS to configured origins`
5. `Day 13 Exercise 5: Add security response headers`
6. `Day 13 Exercise 6: Limit request bodies and collections`
7. `Day 13 Exercise 7: Move JWT key to user secrets`
8. `Day 13 Exercise 8: Rate limit auth and order endpoints`

Run the tests and replace every “record” prompt with your own observed result before submission.
