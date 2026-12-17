using AddisEats.Api.Data; using AddisEats.Api.Models; using Microsoft.AspNetCore.Identity;
namespace AddisEats.Api.Services;
public sealed class AuthService(DemoStore db,IPasswordHasher<User> hasher,TokenService tokens){
 public UserResponse? Register(RegisterRequest r)=>db.Locked(()=>{var m=r.MobileNumber.Trim();if(db.Users.Any(x=>x.MobileNumber==m))return null;var u=new User{MobileNumber=m,PasswordHash="",Role="Customer"};u.PasswordHash=hasher.HashPassword(u,r.Password);db.Users.Add(u);return new(u.Id,u.MobileNumber,u.Role);});
 public AuthResponse? Login(LoginRequest r){var u=db.Locked(()=>db.Users.FirstOrDefault(x=>x.MobileNumber==r.MobileNumber.Trim()));return u is null||hasher.VerifyHashedPassword(u,u.PasswordHash,r.Password)==PasswordVerificationResult.Failed?null:Issue(u);}
 public AuthResponse? Refresh(string raw)=>db.Locked(()=>{var h=TokenService.Hash(raw);if(!db.RefreshTokens.TryGetValue(h,out var old)||old.RevokedAt!=null||old.ExpiresAt<=DateTimeOffset.UtcNow)return null;var u=db.Users.FirstOrDefault(x=>x.Id==old.UserId);if(u is null)return null;var pair=Make(u);old.RevokedAt=DateTimeOffset.UtcNow;old.ReplacedBy=TokenService.Hash(pair.RefreshToken);db.RefreshTokens.Add(old.ReplacedBy,new(){TokenHash=old.ReplacedBy,UserId=u.Id,ExpiresAt=pair.RefreshExpiresAt});return pair;});
 public bool Logout(string raw)=>db.Locked(()=>{if(!db.RefreshTokens.TryGetValue(TokenService.Hash(raw),out var t)||t.RevokedAt!=null)return false;t.RevokedAt=DateTimeOffset.UtcNow;return true;});
 AuthResponse Issue(User u){var p=Make(u);var h=TokenService.Hash(p.RefreshToken);db.Locked(()=>db.RefreshTokens.Add(h,new(){TokenHash=h,UserId=u.Id,ExpiresAt=p.RefreshExpiresAt}));return p;}
 AuthResponse Make(User u){var a=tokens.Access(u);return new(a.Token,a.Expires,TokenService.NewRefresh(),DateTimeOffset.UtcNow.Add(TokenService.RefreshLife));}
}
