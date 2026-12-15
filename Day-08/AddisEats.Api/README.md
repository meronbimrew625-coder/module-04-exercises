# Day 59 — Validation and Error Handling

.NET 8 practice API for the eight Day59 exercises. Swagger is included.

## Run

```powershell
cd AddisEats.Api
dotnet restore
dotnet run --urls http://localhost:5080
```

Swagger: http://localhost:5080/swagger

## Exercise 1 — Data annotations on the order request

`PlaceOrderRequest` uses:
- `[Required]` on restaurant ID, customer name, customer phone, and items, each with a custom message.
- `[Range]` on restaurant ID, with a custom message.
- `[StringLength]` and `[MinLength]` on customer name, with custom messages.
- `[MinLength]` on the items collection.
- The individual item model validates menu item ID and quantity.

`totalEtb` is deliberately not a property of the request.

## Exercise 2 — EthiopianMobileAttribute

Accepted formats:
- `09XXXXXXXX`
- `07XXXXXXXX`
- `+2519XXXXXXXX`
- `+2517XXXXXXXX`

Eight test values:

| Number | Expected |
|---|---|
| `0912345678` | Valid |
| `0712345678` | Valid |
| `+251912345678` | Valid |
| `+251712345678` | Valid |
| `0612345678` | Invalid |
| `091234567` | Invalid |
| `+251612345678` | Invalid |
| `1234567890` | Invalid |

Endpoint `GET /api/v1/validation/phone-tests` returns the test cases. The attribute is applied to `CustomerPhone`; `[Required]` separately handles missing values.

## Exercise 3 — EtbAmountAttribute

The attribute rejects:
- zero and negative values;
- values with more than two decimal places.

Expected checks:
- `480.505` → rejected with HTTP 400.
- `480.50` → accepted with HTTP 200.

Use `POST /api/v1/validation/etb-amount` with body `{ "amount": 480.505 }` and then `{ "amount": 480.50 }`.

## Exercise 4 — IValidatableObject

`PlaceOrderRequest` implements `IValidatableObject` to check rules involving the whole `Items` collection: no item quantity may exceed 20, and the same menu item cannot appear more than once.

A property attribute validates one property value in isolation; it cannot reliably enforce a rule that compares multiple fields or collection entries, so the request type implements `IValidatableObject`.

## Exercise 5 — Result<T> and Error

Added `Results/Result.cs` and `Results/Error.cs`. `IOrderService.Place` returns `Result<Order>` and uses distinct catalogue errors for:
- `RESTAURANT_NOT_FOUND`
- `MENU_ITEM_NOT_FOUND`
- `INVALID_ORDER` (including validation/business input failure path)

The controller maps failures to their catalogue HTTP statuses rather than throwing exceptions for expected business outcomes.

## Exercise 6 — Server-calculated order total

`totalEtb` has been removed from the request type. The client sends only menu item IDs and quantities. `OrderService` looks up authoritative prices in its server-owned menu dictionary and calculates the total.

Minimum order total is 50 ETB. Ordering one Injera at 25 ETB calculates to 25 ETB and returns `ORDER_TOTAL_TOO_LOW` with HTTP 422. The client cannot override the amount by submitting a `totalEtb` field; unknown JSON properties are not used in the calculation.

## Exercise 7 — Exception middleware

`ExceptionHandlingMiddleware` is registered before Swagger and controller endpoints in `Program.cs`. It logs the exception server-side and returns only:
- code `INTERNAL_ERROR`
- a safe generic message
- `traceId`

It does not return the exception message, stack trace, or internal details. Trigger it with `GET /api/v1/orders/debug/throw`.

Expected response status: **500**. Confirm the body has a `traceId` and does not contain `stackTrace` or the deliberate exception text.

## Exercise 8 — Error catalogue request evidence

The catalogue has eight business/validation codes:

| Code | Status | Trigger |
|---|---:|---|
| `RESTAURANT_NOT_FOUND` | 404 | Submit an order with restaurantId 99 |
| `MENU_ITEM_NOT_FOUND` | 404 | Submit an order with menuItemId 999 |
| `INVALID_ORDER` | 400 | Submit invalid order fields |
| `INVALID_PHONE` | 400 | Invalid phone is rejected by model validation; the framework response is a validation problem |
| `INVALID_ETB_AMOUNT` | 400 | Submit amount 480.505 |
| `ORDER_TOTAL_TOO_LOW` | 422 | Submit one Injera (server total 25 ETB) |
| `ORDER_NOT_FOUND` | 404 | Request an order ID that does not exist |
| `INTERNAL_ERROR` | 500 | Call the deliberate exception test endpoint |

### Record the actual full response bodies

Run the requests in `AddisEats.Api.http` or Swagger. Paste the actual response body from your run into each row below. Do not copy an example as if it were captured evidence.

| Code | Actual response body from your run |
|---|---|
| `RESTAURANT_NOT_FOUND` | PASTE ACTUAL BODY |
| `MENU_ITEM_NOT_FOUND` | PASTE ACTUAL BODY |
| `INVALID_ORDER` | PASTE ACTUAL BODY |
| `INVALID_PHONE` | PASTE ACTUAL BODY |
| `INVALID_ETB_AMOUNT` | PASTE ACTUAL BODY |
| `ORDER_TOTAL_TOO_LOW` | PASTE ACTUAL BODY |
| `ORDER_NOT_FOUND` | PASTE ACTUAL BODY |
| `INTERNAL_ERROR` | PASTE ACTUAL BODY |

Note: The built-in ASP.NET Core model-validation response for `INVALID_PHONE` and `INVALID_ETB_AMOUNT` is a validation-problem response, and does not currently add the catalogue `code` field. The catalogue lists the intended stable code; if your instructor requires the code in every actual body, add a custom invalid-model-state response factory in `Program.cs` and capture the updated bodies.

## One commit per exercise

Suggested commit messages:
1. `Day 59 Exercise 1: Add order request annotations`
2. `Day 59 Exercise 2: Validate Ethiopian mobile numbers`
3. `Day 59 Exercise 3: Validate ETB amounts`
4. `Day 59 Exercise 4: Add cross-field validation`
5. `Day 59 Exercise 5: Add Result and Error types`
6. `Day 59 Exercise 6: Calculate order total on server`
7. `Day 59 Exercise 7: Add exception middleware`
8. `Day 59 Exercise 8: Record error catalogue responses`

This starter contains the combined implementation. If your instructor checks the history, stage the relevant files/changes for each exercise and commit each one before proceeding to the next.
