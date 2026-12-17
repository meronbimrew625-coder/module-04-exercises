using System.Text;
using AddisEats.Api.Data;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
var b=WebApplication.CreateBuilder(args);
b.Services.AddControllers(); b.Services.AddEndpointsApiExplorer(); b.Services.AddSwaggerGen();
b.Services.AddSingleton<DemoStore>(); b.Services.AddSingleton<IPasswordHasher<User>,PasswordHasher<User>>();
b.Services.AddSingleton<TokenService>(); b.Services.AddScoped<AuthService>(); b.Services.AddScoped<IOrderService,OrderService>();
var j=b.Configuration.GetSection("Jwt"); var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(j["SigningKey"]!));
b.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>o.TokenValidationParameters=new TokenValidationParameters {
 ValidateIssuer=true,ValidIssuer=j["Issuer"],ValidateAudience=true,ValidAudience=j["Audience"],
 ValidateLifetime=true,ValidateIssuerSigningKey=true,IssuerSigningKey=key,ClockSkew=TimeSpan.FromSeconds(30),
 RoleClaimType=System.Security.Claims.ClaimTypes.Role });
b.Services.AddAuthorization();
var app=b.Build(); if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
app.UseHttpsRedirection(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
app.Services.GetRequiredService<DemoStore>().Seed(app.Services.GetRequiredService<IPasswordHasher<User>>());
app.Run();
