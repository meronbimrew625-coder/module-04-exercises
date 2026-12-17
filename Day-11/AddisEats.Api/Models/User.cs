namespace AddisEats.Api.Models;
public sealed class User { public Guid Id {get;set;}=Guid.NewGuid(); public required string MobileNumber {get;set;} public required string PasswordHash {get;set;} public required string Role {get;set;} }
