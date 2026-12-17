using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AddisEats.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace AddisEats.Api.Services;

public sealed class TokenService(IConfiguration configuration)
{
    public AuthResponse Create(User user)
    {
        var section = configuration.GetSection("Jwt");
        var expires = DateTimeOffset.UtcNow.AddMinutes(15);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.MobileNumber),
            new(ClaimTypes.Role, user.Role)
        };

        if (user.RestaurantId is not null)
            claims.Add(new Claim("restaurant_id", user.RestaurantId));
        if (user.RestaurantVerified)
            claims.Add(new Claim("restaurant_verified", "true"));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(section["SigningKey"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: section["Issuer"],
            audience: section["Audience"],
            claims: claims,
            expires: expires.UtcDateTime,
            signingCredentials: credentials);

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), expires, user.Role);
    }
}
