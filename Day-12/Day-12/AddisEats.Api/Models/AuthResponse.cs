namespace AddisEats.Api.Models;

public sealed record AuthResponse(string AccessToken, DateTimeOffset ExpiresAtUtc, string Role);
