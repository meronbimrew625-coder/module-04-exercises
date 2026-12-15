# Day 57 – Routing, Query Binding, Swagger, Orders and JSON
Run `dotnet restore`, then `dotnet run`. Swagger: http://localhost:5080/swagger

## 1. Route constraint
`GET /api/v1/restaurants/{id:int}`. `/api/v1/restaurants/abc` should be 404 because the route constraint prevents a match.

## 2. Route token mismatch
Temporarily use `[HttpGet("{restaurantId:int}")]` on `GetOne(int id)`. It compiles because C# does not compare route token names with method parameter names. At runtime `id` is not populated from `restaurantId` and normally remains 0. Restore `{id:int}` after observing.

## 3. Query object
`RestaurantQuery` has Area, MaxFeeEtb, Page, Limit. `[FromQuery]` binds it and the controller passes the same object to the service unchanged.

## 4. Multiple areas
Try `?areas=Bole&areas=Piassa`. It filters across both values. With no areas supplied, no area filter is applied. Singular `area` is also supported as fallback.

## 5. Ambiguous routes
See `Exercise5/README-Exercise5.md`. Temporarily copy the demo `.cs.txt` file into Controllers with `.cs` extension, run the app, record the exact exception below, then delete the copied `.cs` file.
Paste your actual exception here: [capture from your machine]
Fix 1: use constraints `{id:int}` and `{name:alpha}`.
Fix 2: use a distinct literal path such as `by-name/{name:alpha}`. Active controller shows Fix 2.

## 6. Swagger schema screenshots
`GetOne` returns `ActionResult<RestaurantDto>`. In Swagger expand GET `/api/v1/restaurants/{id}` and capture the schema.
For BEFORE screenshot, temporarily change the signature to `IActionResult`, rebuild, refresh Swagger, and capture. Restore `ActionResult<RestaurantDto>`.
Save `screenshots/exercise6-before.png` and `screenshots/exercise6-after.png`. The typed result communicates the success response DTO to API metadata/Swagger.

## 7. Orders
GET `/api/v1/orders/{id:int}` and POST `/api/v1/orders` are implemented. POST uses `CreatedAtAction`, returns 201 Created and a `Location` header to the GET endpoint. Use the .http request and inspect response headers.

## 8. JSON options
Program.cs configures camelCase, omits null properties, and serializes enums as strings. POST an order with `deliveryNote:null`: the response should omit deliveryNote and show status as a string (e.g. `Pending`).
Record your actual response bodies:
Before: [paste captured body before options]
After: [paste captured body after options]

## One commit per exercise
1. `Day 57 Exercise 1: Constrain restaurant id route`
2. `Day 57 Exercise 2: Demonstrate route parameter binding`
3. `Day 57 Exercise 3: Bind restaurant query object`
4. `Day 57 Exercise 4: Support multiple area filters`
5. `Day 57 Exercise 5: Reproduce and fix ambiguous routes`
6. `Day 57 Exercise 6: Document typed Swagger response`
7. `Day 57 Exercise 7: Add orders endpoints`
8. `Day 57 Exercise 8: Configure JSON serialization`

The exact runtime exception, screenshots, and before/after response bodies must be captured from your own run; do not invent evidence.
