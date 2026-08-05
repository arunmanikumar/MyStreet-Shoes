using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MyStreet.Api.Middleware;
using MyStreet.Application.Interfaces.Authentication;
using MyStreet.Application.Interfaces.Repositories;
using MyStreet.Application.Interfaces.Services;
using MyStreet.Application.Services;
using MyStreet.Infrastructure.Authentication;
using MyStreet.Infrastructure.Data;
using MyStreet.Infrastructure.Repositories;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>(o=>o.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IUserRepository,UserRepository>(); builder.Services.AddScoped<IProductRepository,ProductRepository>(); builder.Services.AddScoped<IOrderRepository,OrderRepository>();
builder.Services.AddScoped<IPasswordHasher,PasswordHasher>(); builder.Services.AddScoped<IJwtTokenGenerator,JwtTokenGenerator>();
builder.Services.AddScoped<IAuthService,AuthService>(); builder.Services.AddScoped<IProductService,ProductService>(); builder.Services.AddScoped<IOrderService,OrderService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>o.TokenValidationParameters=new TokenValidationParameters{ValidateIssuer=true,ValidateAudience=true,ValidateLifetime=true,ValidateIssuerSigningKey=true,ValidIssuer=builder.Configuration["Jwt:Issuer"],ValidAudience=builder.Configuration["Jwt:Audience"],IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key is missing.")))});
builder.Services.AddAuthorization(o=>o.AddPolicy("AdminOnly",p=>p.RequireAuthenticatedUser().RequireClaim("isAdmin","true")));
builder.Services.AddControllers(); builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o=>{o.SwaggerDoc("v1",new OpenApiInfo{Title="MyStreet Sneakers API",Version="v1"});o.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme{Type=SecuritySchemeType.Http,Scheme="bearer",BearerFormat="JWT",Description="Enter the JWT token."});o.AddSecurityRequirement(d=>new OpenApiSecurityRequirement{{new OpenApiSecuritySchemeReference("Bearer",d),new List<string>()}});});
builder.Services.AddHealthChecks(); builder.Services.AddCors(o=>o.AddPolicy("frontend",p=>p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
var app=builder.Build(); app.UseMiddleware<ExceptionHandlingMiddleware>();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
app.UseCors("frontend"); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); app.MapHealthChecks("/health"); app.MapGet("/",()=>Results.Ok(new{application="MyStreet Sneakers API",status="Running",framework=".NET 10"}));
using(var scope=app.Services.CreateScope()) await DbSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
app.Run();
public partial class Program { }
