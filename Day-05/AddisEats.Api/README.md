# Day 56 – AddisEats Restaurant API

This is a separate Day 56 project folder. It does not overwrite your existing Day 55 project.

## Run
Open PowerShell in this folder and run:

```powershell
dotnet restore
dotnet run
```

Swagger: http://localhost:5080/swagger

## Endpoints
- `GET /api/v1/restaurants?page=1&limit=5`
- `GET /api/v1/restaurants?area=Bole&page=1&limit=5`
- `GET /api/v1/restaurants/{id}/menu`

Twelve restaurants are seeded across Bole (4), Kazanchis (2), Piazza (3), and CMC (3). Pagination uses `Skip` and `Take`. The DTO deliberately omits `OwnerPhone` and `CommissionRate`.

## Exercise 6 – important distinction
A nonexistent restaurant is a missing resource and returns **404**. An existing restaurant with no menu items returns **200** with an empty JSON array (`[]`). Restaurant ID 4 exists and has no menu items, so use `/api/v1/restaurants/4/menu` to verify this case.

## React CORS
The configured frontend origin is `http://localhost:5173`. If your React app runs on another port, change the origin in `Program.cs` to match the exact browser origin.

Example:

```javascript
fetch("http://localhost:5080/api/v1/restaurants?page=1&limit=5")
  .then(response => {
    if (!response.ok) throw new Error("Could not load restaurants");
    return response.json();
  })
  .then(data => setRestaurants(data))
  .catch(error => console.error(error));
```

Take a screenshot of your React app showing the restaurant list and save it under a `screenshots` folder before the final exercise commit.

## Suggested separate commit messages
1. `Day 56 Exercise 1: Scaffold restaurant API`
2. `Day 56 Exercise 2: Add restaurant entity and DTO`
3. `Day 56 Exercise 3: Seed twelve restaurants`
4. `Day 56 Exercise 4: Add restaurant service`
5. `Day 56 Exercise 5: Add restaurant search and pagination`
6. `Day 56 Exercise 6: Handle menu empty cases`
7. `Day 56 Exercise 7: Add HTTP request examples`
8. `Day 56 Exercise 8: Configure React CORS`

Make one commit after each exercise as requested by your assignment. Use your existing Module 04 Git repository root; do not run `git init` in this project.
