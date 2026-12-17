# Day 12 — Authorization, resource ownership, and policies

.NET 8 AddisEats API exercises. Run from this folder:

```powershell
dotnet restore
dotnet run --urls http://localhost:5080
```

Swagger: `http://localhost:5080/swagger`

> This is a teaching scaffold with in-memory data and a development-only JWT signing key. Do not deploy it. Replace the key and use persistent storage and HTTPS in a real system.

## Demo accounts

| Role | Mobile | Password | Notes |
|---|---|---|---|
| Customer 1 | +251911111111 | Customer123! | owns `order-100` |
| Customer 2 | +251922222222 | Customer123! | owns `order-200` |
| Verified restaurant | +251933333333 | Restaurant123! | restaurant-1 |
| Unverified restaurant | +251944444444 | Restaurant123! | restaurant-2 |
| Courier | +251955555555 | Courier123! | no restaurant claim |

Log in at `POST /api/v1/auth/login` to get a 15-minute access token. Use `Authorization: Bearer <token>`.

## 1. Permission matrix

Complete or amend this matrix if you add endpoints. `Anonymous` means no token is required.

| Endpoint | Anonymous | Customer | Restaurant | Courier |
|---|---:|---:|---:|---:|
| GET /api/v1/restaurants | Allow | Allow | Allow | Allow |
| GET /api/v1/menus | Allow | Allow | Allow | Allow |
| POST /api/v1/menus | Deny | Deny | Allow | Deny |
| POST /api/v1/menus/verified-special | Deny | Deny | Verified only | Deny |
| GET /api/v1/orders | Deny | Own orders | Orders for own restaurant | Deny |
| GET /api/v1/orders/{id} | Deny | Own order only | Order for own restaurant only | Deny |
| POST /api/v1/auth/login | Allow | Allow | Allow | Allow |

## 2. Controller authorization

`[Authorize]` is applied at controller level to browse and order controllers. Public browse actions use `[AllowAnonymous]`. The login controller is public.

## 3. Fallback policy

The fallback policy requires an authenticated user when no endpoint metadata overrides it. Explicitly public endpoints use `[AllowAnonymous]`.

Record any additional endpoint that unexpectedly returns 401 here, and decide whether it should be public or protected:

- Endpoint:
- Observed response:
- Expected response:
- Decision and reason:

## 4. Role authorization — 403 versus 401

Call `POST /api/v1/menus` with a courier token:
- No/invalid token should return **401 Unauthorized**.
- Valid courier token should return **403 Forbidden**, because the caller is authenticated but lacks the Restaurant role.

Record your actual status and response:
- Courier response:

## 5. OrderOwnerHandler — customer ownership

`OrderOwnerHandler` compares the authenticated subject with `Order.CustomerId`. `OrdersController.GetOne` calls `IAuthorizationService.AuthorizeAsync` with the order resource.

Test with two separate customer logins:

| Caller | Requested order | Expected |
|---|---|---|
| Customer 1 | order-100 | 200 |
| Customer 1 | order-200 | 403 |
| Customer 2 | order-200 | 200 |
| Customer 2 | order-100 | 403 |

Record the two cross-customer responses from your own run:
- Customer 1 reading customer 2's order:
- Customer 2 reading customer 1's order:

## 6. Restaurant resource handler

`RestaurantOrderHandler` succeeds only when the caller has the Restaurant role and its `restaurant_id` claim matches the order's `RestaurantId`. Both handlers share a `ReadOrderRequirement`; authorization succeeds if either handler calls `context.Succeed` for that requirement. This lets the customer owner OR the correct restaurant read the order without granting access to unrelated orders.

Record:
- Restaurant 1 reading order-100:
- Restaurant 1 reading order-200:
- Restaurant 2 reading order-200:

## 7. VerifiedRestaurant policy

The policy requires both role `Restaurant` and claim `restaurant_verified=true`.

Why this cannot be expressed with `[Authorize(Roles = "...")]` alone: a roles attribute checks role membership, but cannot also require an arbitrary claim; a named policy can combine both requirements.

Test `/api/v1/menus/verified-special` with verified and unverified restaurant tokens:
- Verified restaurant:
- Unverified restaurant:

## 8. Swagger 401 and 403 documentation

Protected menu and order actions declare 401 and 403 response metadata. Check Swagger and record which affected operations show both responses:
- Operations checked:
- Any missing response metadata:

## Suggested one-commit-per-exercise plan

The exercises build on one another. Make a commit after completing and testing each step, rather than committing the entire scaffold eight times:

1. `Day 12 Exercise 1: Document authorization permission matrix`
2. `Day 12 Exercise 2: Add controller and action authorization`
3. `Day 12 Exercise 3: Require authentication by fallback policy`
4. `Day 12 Exercise 4: Restrict menu creation by restaurant role`
5. `Day 12 Exercise 5: Enforce customer order ownership`
6. `Day 12 Exercise 6: Authorize restaurant order access`
7. `Day 12 Exercise 7: Add verified restaurant policy`
8. `Day 12 Exercise 8: Document authorization responses in Swagger`

The scaffold includes the final implementation to help you test the full flow. For a strict assignment submission, use the commit plan above while applying each exercise in sequence. Do not claim test results in this README until you have run the requests yourself.
