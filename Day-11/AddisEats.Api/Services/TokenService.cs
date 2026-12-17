using System.IdentityModel.Tokens.Jwt; using System.Security.Claims; using System.Security.Cryptography; using System.Text; using AddisEats.Api.Models; using Microsoft.IdentityModel.Tokens;
namespace AddisEats.Api.Services;
public sealed class TokenService(IConfiguration c){
 public static readonly TimeSpan AccessLife=TimeSpan.FromMinutes(15),RefreshLife=TimeSpan.FromDays(14);
 public (string Token,DateTimeOffset Expires) Access(User u){var s=c.GetSection("Jwt");var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(s["SigningKey"]!));var now=DateTime.UtcNow;var exp=new DateTimeOffset(now.Add(AccessLife));var claims=new[]{new Claim(JwtRegisteredClaimNames.Sub,u.Id.ToString()),new Claim(JwtRegisteredClaimNames.UniqueName,u.MobileNumber),new Claim(ClaimTypes.Role,u.Role),new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString("N"))};var jwt=new JwtSecurityToken(s["Issuer"],s["Audience"],claims,now,exp.UtcDateTime,new SigningCredentials(key,SecurityAlgorithms.HmacSha256));return(new JwtSecurityTokenHandler().WriteToken(jwt),exp);}
 public static string NewRefresh()=>Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
 public static string Hash(string t)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(t)));
}
