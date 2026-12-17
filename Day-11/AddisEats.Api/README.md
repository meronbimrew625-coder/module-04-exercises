# Day 62 — Authentication and Refresh Token Rotation

.NET 8 learning scaffold. Run `dotnet restore` then `dotnet run --urls http://localhost:5080`. Swagger: http://localhost:5080/swagger.

## Seeded local demo users

| Role | Mobile | Password |
|---|---|---|
| Customer | +251911111111 | Customer123! |
| Restaurant | +251922222222 | Restaurant123! |
| Courier | +251933333333 | Courier123! |

These credentials and the signing key in appsettings.json are development-only. Never reuse them in production.

## Eight exercises — make one commit each

1. User entity stores Ethiopian mobile, password hash, role. Seed customer, restaurant, courier.
2. `POST /api/v1/auth/register` uses `PasswordHasher<User>`. Response is `UserResponse`, containing no password/hash. Inspect response JSON.
3. Login returns a 15-minute access JWT and 14-day opaque refresh token.
4. JWT bearer validates issuer, audience, lifetime, signing key; ClockSkew is 30 seconds. In a scratch branch move `UseAuthentication` below `UseAuthorization`, test protected route, record result, then restore.
5. Orders controller uses `[Authorize]` and documents 401. No-token request should be 401, not 500.
6. **Refresh rotation (main exercise):** login and save refresh token A locally. Refresh A to get pair B. A is marked revoked; `ReplacedBy` stores the hash of B. Present A again: expected 401. Record observed response/status:
   - Old token replay result:
   - Explain rotation/replay protection:
7. Logout revokes the refresh token. Test the protected endpoint with the still-unexpired access token. Expected: it can still work until JWT expiry because access JWTs are stateless; refresh revocation prevents renewal. Record actual result:
8. Decode a disposable exercise token only. Never paste a real customer's token into jwt.io or any public site. Record claims without real personal values:
   | Claim | Meaning/value category | Comfortable showing customer? | Why? |
   |---|---|---|---|
   | sub | | | |
   | unique_name | | | |
   | role | | | |
   | jti | | | |
   | iss / aud / exp / nbf | | | |

## Security notes

Refresh tokens are cryptographically random opaque strings; only SHA-256 hashes are stored. Rotation revokes the old token and stores `ReplacedBy` as the new token hash. Reuse of the old token returns 401. Logout revokes refresh only; immediate access-token revocation needs a denylist or other server-side strategy. This scaffold uses in-memory data and a development signing key; production needs persistent transactional storage, managed secrets, rate limits, normalized phone numbers, and a defined refresh-token reuse response policy. Never commit tokens, passwords, or signing secrets.

## Suggested commit messages

```text
Day 62 Exercise 1: Add user entity and seed roles
Day 62 Exercise 2: Implement password-hashed registration
Day 62 Exercise 3: Issue access and refresh tokens
Day 62 Exercise 4: Configure JWT bearer validation
Day 62 Exercise 5: Protect order endpoints
Day 62 Exercise 6: Implement refresh token rotation
Day 62 Exercise 7: Revoke refresh tokens on logout
Day 62 Exercise 8: Review JWT claims and privacy
```
