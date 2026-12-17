using AddisEats.Api.Data;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
[AllowAnonymous]
public sealed class AuthController(
    DemoStore store,
    IPasswordHasher<User> hasher,
    TokenService tokens) : ControllerBase
{
    [HttpPost("register")]
    [EnableRateLimiting("AuthLimit")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult Register(RegisterRequest request)
    {
        if (store.Users.Any(u => u.MobileNumber == request.MobileNumber))
            return Conflict(new { error = "Mobile number already registered." });

        var user = new User
        {
            Id = Guid.NewGuid().ToString("N"),
            MobileNumber = request.MobileNumber,
            PasswordHash = "",
            Role = "Customer"
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        store.Users.Add(user);
        return StatusCode(StatusCodes.Status201Created, new { user.Id, user.MobileNumber, user.Role });
    }

    [HttpPost("login")]
    [EnableRateLimiting("AuthLimit")]
    [ProducesResponseType<string>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult Login(LoginRequest request)
    {
        var user = store.Users.SingleOrDefault(u => u.MobileNumber == request.MobileNumber);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
            == PasswordVerificationResult.Failed)
            return Unauthorized();

        return Ok(new { accessToken = tokens.Create(user), expiresInMinutes = 15 });
    }
}
