namespace AddisEats.Api.Models;
public sealed class RefreshTokenRecord { public required string TokenHash {get;init;} public required Guid UserId {get;init;} public DateTimeOffset ExpiresAt {get;init;} public DateTimeOffset? RevokedAt {get;set;} public string? ReplacedBy {get;set;} }
