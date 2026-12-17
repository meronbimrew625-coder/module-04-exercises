using AddisEats.Api.Models; using Microsoft.AspNetCore.Identity;
namespace AddisEats.Api.Data;
public sealed class DemoStore {
 readonly object gate=new(); public List<User> Users {get;}=[]; public Dictionary<string,RefreshTokenRecord> RefreshTokens {get;}=[];
 public T Locked<T>(Func<T> f){lock(gate)return f();}
 public void Seed(IPasswordHasher<User> h){if(Users.Count>0)return; Add(h,"+251911111111","Customer123!","Customer");Add(h,"+251922222222","Restaurant123!","Restaurant");Add(h,"+251933333333","Courier123!","Courier");}
 void Add(IPasswordHasher<User> h,string m,string p,string r){var u=new User{MobileNumber=m,PasswordHash="",Role=r};u.PasswordHash=h.HashPassword(u,p);Users.Add(u);}
}
