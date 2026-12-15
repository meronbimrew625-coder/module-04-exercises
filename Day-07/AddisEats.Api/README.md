# Day 58 — API Design Exercises

This project is the Day58 practice API for AddisEats. It includes the route design, error catalogue, technology comparison, and a consistent policy for unknown query parameters. Exercise 6 is a worksheet because the twelve original class routes were not supplied; replace the placeholders with the exact handout routes.

## Run the API

Requirements: .NET 8 SDK.

```powershell
cd AddisEats.Api
dotnet restore
dotnet run --urls http://localhost:5080
```

Swagger: http://localhost:5080/swagger

## Exercise 1 — Complete route table

| Method | Path | Purpose | Success | Failure codes |
|---|---|---|---|---|
| GET | `/api/v1/restaurants` | Search and page restaurants | 200 | 400 |
| GET | `/api/v1/restaurants/{id}` | Get one restaurant by identifier | 200 | 404 |
| GET | `/api/v1/orders/{id}` | Get one order by identifier | 200 | 404 |
| POST | `/api/v1/orders` | Create an order | 201 | 400 |
| POST | `/api/v1/orders/{id}/cancellation` | Cancel an order | 204 | 404, 409 |
| GET | `/api/v1/restaurants/{restaurantId}/menu` | Get a restaurant's menu | 200 | 404 |
| PUT | `/api/v1/restaurants/{restaurantId}/menu` | Replace a restaurant's menu (demo endpoint) | 204 | 403 |

Notes:
- The `{id}` and `{restaurantId}` segments are constrained to integers in the controller route attributes (`{id:int}`, `{restaurantId:int}`). A non-integer value such as `abc` does not match those routes and results in 404.
- Framework-level malformed JSON and model-validation failures can also return 400 on endpoints using `[ApiController]`.
- The menu endpoints are intentionally minimal demonstration endpoints; persistence and authorization are not implemented.

## Exercise 2 — Identifier or filter

| Path segment | Classification | Reason |
|---|---|---|
| `api` | Resource namespace/version marker | Not an identifier or filter |
| `v1` | API version | Not an identifier or filter |
| `restaurants` | Resource collection | Not an identifier or filter |
| `{id}` in `/restaurants/{id}` | Identifier | Selects one restaurant |
| `{restaurantId}` in menu paths | Identifier | Selects the parent restaurant |
| `orders` | Resource collection | Not an identifier or filter |
| `{id}` in `/orders/{id}` | Identifier | Selects one order |
| `cancellation` | Action/sub-resource name | Describes the cancellation operation |
| `menu` | Sub-resource | Names the menu resource |

Filters such as `area`, `maxFeeEtb`, `page`, and `limit` belong in the query string, not in path segments. This design keeps the collection path stable while clients vary their search criteria.

## Exercise 3 — Rewrite verbs in paths three ways

There are no verb-based path segments in the collection or item routes. The cancellation operation uses a noun sub-resource, `cancellation`, rather than a verb. The menu path names a resource, not an action.

Examples of how a verb-style route such as `GET /api/v1/getRestaurants` can be redesigned:

1. Resource-oriented collection: `GET /api/v1/restaurants`
2. Query/filter form: `GET /api/v1/restaurants?area=Bole`
3. Search sub-resource: `GET /api/v1/restaurant-searches?area=Bole`

Chosen approach: `GET /api/v1/restaurants?area=Bole`, because searching is a read of the restaurant collection and query parameters express the filters without adding an action verb to the path.

For a verb-style cancellation route such as `POST /api/v1/cancelOrder/101`, alternatives are:
1. `POST /api/v1/orders/101/cancellation`
2. `PATCH /api/v1/orders/101` with status set to `Cancelled`
3. `DELETE /api/v1/orders/101` only if the API's semantics truly mean deleting the order.

Chosen approach: `POST /api/v1/orders/101/cancellation`, because cancellation is a distinct business operation and the noun sub-resource makes that intent explicit without pretending the order record is deleted.

## Exercise 4 — Error catalogue

| Code | HTTP status | Message | When it is used |
|---|---:|---|---|
| `VALIDATION_ERROR` | 400 | One or more request values are invalid. | Invalid body or query values |
| `UNKNOWN_QUERY_PARAMETER` | 400 | The request contains an unsupported query parameter. | Query key is not allowed on that endpoint |
| `RESTAURANT_NOT_FOUND` | 404 | The requested restaurant was not found. | Restaurant identifier does not exist |
| `ORDER_NOT_FOUND` | 404 | The requested order was not found. | Order identifier does not exist |
| `MENU_NOT_FOUND` | 404 | The requested menu was not found. | No menu exists for the restaurant |
| `ORDER_ALREADY_DELIVERED` | 409 | A delivered order cannot be cancelled. | Cancellation conflicts with current order state |
| `NEGATIVE_ORDER_TOTAL` | 400 | The order total cannot be negative. | ETB total is below zero |
| `FORBIDDEN` | 403 | You do not have permission to perform this operation. | Authenticated caller lacks required permission |
| `UNAUTHENTICATED` | 401 | Authentication is required. | No valid authentication credentials |

The catalogue is the API's agreed contract. The sample controllers currently return standard `ProblemDetails` responses; production code should add stable machine-readable `code` values matching this table.

## Exercise 5 — Status code and justification

- Search returns no rows: **200 OK** — the search request succeeded; an empty collection is a valid result, not a missing endpoint.
- Cancel an order already delivered: **409 Conflict** — the request conflicts with the order's current state and cannot be applied.
- Request has a negative ETB total: **400 Bad Request** — the supplied value violates request validation and business input rules.
- A valid courier token attempts to edit a menu: **403 Forbidden** — the caller is authenticated, but does not have the required authorization role. (A missing or invalid token would instead be 401.)

## Exercise 6 — Rewrite the twelve class routes

The class handout was not included when this ZIP was prepared. Do not invent the original routes. Paste the exact twelve original routes from the handout into the table below, then fill in the redesign and naming rule.

| # | Original route from handout | Rule broken | Redesigned route | Reason |
|---:|---|---|---|---|
| 1 | PASTE CLASS ROUTE 1 |  |  |  |
| 2 | PASTE CLASS ROUTE 2 |  |  |  |
| 3 | PASTE CLASS ROUTE 3 |  |  |  |
| 4 | PASTE CLASS ROUTE 4 |  |  |  |
| 5 | PASTE CLASS ROUTE 5 |  |  |  |
| 6 | PASTE CLASS ROUTE 6 |  |  |  |
| 7 | PASTE CLASS ROUTE 7 |  |  |  |
| 8 | PASTE CLASS ROUTE 8 |  |  |  |
| 9 | PASTE CLASS ROUTE 9 |  |  |  |
| 10 | PASTE CLASS ROUTE 10 |  |  |  |
| 11 | PASTE CLASS ROUTE 11 |  |  |  |
| 12 | PASTE CLASS ROUTE 12 |  |  |  |

Rules to check: use plural resource nouns for collections; use identifiers for individual resources; use query parameters for filters; avoid verbs/action names in paths where an HTTP method or resource sub-resource expresses the operation; keep naming consistent; avoid exposing implementation details; use nested paths only when the relationship is meaningful.

## Exercise 7 — REST, GraphQL, or gRPC

**Public mobile API — REST.** REST is broadly supported by mobile networking libraries, HTTP tooling, and API gateways, and its resource URLs and standard status codes are straightforward to debug. It also supports caching patterns that are useful for public read-heavy endpoints.

**Internal service-to-service call — gRPC.** gRPC provides strongly typed contracts through Protocol Buffers and efficient binary communication, which are useful when both services are controlled by the same organization. It also supports streaming and generated client/server code.

**Dashboard needing six resources on one screen — GraphQL.** GraphQL lets the dashboard request the exact fields it needs across related resources in one query, reducing over-fetching and multiple round trips. It is especially useful when the screen's data composition changes frequently, although caching and authorization need deliberate design.

## Exercise 8 — Unknown query parameter policy

**Decision: reject unknown query parameters with HTTP 400 Bad Request.**

Reason: rejecting misspelled or unsupported parameters makes client mistakes visible instead of silently returning misleading results. Each controller action declares its accepted query keys using `[AllowedQueryParameters]`; the filter compares names case-insensitively and returns a `ValidationProblemDetails` response for unknown keys.

Examples:
- `GET /api/v1/restaurants?area=Bole` → accepted.
- `GET /api/v1/restaurants?colour=blue` → rejected with 400.
- `GET /api/v1/orders/101?debug=true` → rejected with 400.

When adding a query parameter to an endpoint, update both its request model and the corresponding `[AllowedQueryParameters(...)]` list. This keeps the policy consistent.

## Suggested one-commit-per-exercise sequence

The ZIP contains the complete starter implementation and README sections. To satisfy a strict one-commit-per-exercise requirement, make each exercise's documentation/code change and commit it before moving to the next exercise. Suggested messages:

1. `Day 58 Exercise 1: Document route table`
2. `Day 58 Exercise 2: Classify path segments`
3. `Day 58 Exercise 3: Remove verbs from paths`
4. `Day 58 Exercise 4: Add error catalogue`
5. `Day 58 Exercise 5: Justify HTTP status codes`
6. `Day 58 Exercise 6: Redesign class routes`
7. `Day 58 Exercise 7: Compare API technologies`
8. `Day 58 Exercise 8: Reject unknown query parameters`

The starter ZIP already includes the sections and example implementation. If your instructor expects the eight commits to show the work in sequence, stage only the relevant changes for each commit rather than committing the whole folder at once.
