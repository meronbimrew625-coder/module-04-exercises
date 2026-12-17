using System.ComponentModel.DataAnnotations;
namespace AddisEats.Api.Models;
public sealed class RegisterRequest { [Required,RegularExpression(@"^(09|07)\d{8}$|^\+251(9|7)\d{8}$")] public string MobileNumber {get;set;}=""; [Required,MinLength(8)] public string Password {get;set;}=""; }
public sealed class LoginRequest { [Required] public string MobileNumber {get;set;}=""; [Required] public string Password {get;set;}=""; }
public sealed class RefreshRequest { [Required] public string RefreshToken {get;set;}=""; }
public sealed class LogoutRequest { [Required] public string RefreshToken {get;set;}=""; }
public sealed record AuthResponse(string AccessToken,DateTimeOffset AccessTokenExpiresAt,string RefreshToken,DateTimeOffset RefreshTokenExpiresAt);
public sealed record UserResponse(Guid Id,string MobileNumber,string Role);
public sealed record OrderDto(int Id,string Description,decimal TotalEtb);
