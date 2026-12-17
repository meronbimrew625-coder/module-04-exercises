using AddisEats.Api.Models;using AddisEats.Api.Services;using Microsoft.AspNetCore.Mvc;
namespace AddisEats.Api.Controllers;
[ApiController][Route("api/v1/auth")]
public sealed class AuthController(AuthService auth):ControllerBase{
 [HttpPost("register")][ProducesResponseType(typeof(UserResponse),201)][ProducesResponseType(typeof(ProblemDetails),409)]
 public ActionResult<UserResponse> Register(RegisterRequest r){var u=auth.Register(r);return u is null?Conflict(new ProblemDetails{Title="Mobile number already registered",Status=409}):StatusCode(201,u);}
 [HttpPost("login")][ProducesResponseType(typeof(AuthResponse),200)][ProducesResponseType(typeof(ProblemDetails),401)]
 public ActionResult<AuthResponse> Login(LoginRequest r){var p=auth.Login(r);return p is null?Unauthorized(new ProblemDetails{Title="Invalid credentials",Status=401}):Ok(p);}
 [HttpPost("refresh")][ProducesResponseType(typeof(AuthResponse),200)][ProducesResponseType(typeof(ProblemDetails),401)]
 public ActionResult<AuthResponse> Refresh(RefreshRequest r){var p=auth.Refresh(r.RefreshToken);return p is null?Unauthorized(new ProblemDetails{Title="Refresh token invalid, expired, or revoked",Status=401}):Ok(p);}
 [HttpPost("logout")][ProducesResponseType(204)][ProducesResponseType(typeof(ProblemDetails),400)]
 public IActionResult Logout(LogoutRequest r)=>auth.Logout(r.RefreshToken)?NoContent():BadRequest(new ProblemDetails{Title="Refresh token invalid or revoked",Status=400});
}
