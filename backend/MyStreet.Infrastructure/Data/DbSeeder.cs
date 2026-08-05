using Microsoft.EntityFrameworkCore;
using MyStreet.Domain.Entities;
namespace MyStreet.Infrastructure.Data;
public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();
        if(!await context.Users.AnyAsync()) context.Users.AddRange(
            new User{Id=Guid.NewGuid(),FirstName="Admin",LastName="User",Email="admin@mystreet.com",PasswordHash=BCrypt.Net.BCrypt.HashPassword("Admin@123"),IsAdmin=true,CreatedAt=DateTime.UtcNow},
            new User{Id=Guid.NewGuid(),FirstName="Normal",LastName="User",Email="user@mystreet.com",PasswordHash=BCrypt.Net.BCrypt.HashPassword("User@123"),IsAdmin=false,CreatedAt=DateTime.UtcNow});
        if(!await context.Products.AnyAsync()) context.Products.AddRange(
            P("Nike Air Max 270","Nike",150,"Comfortable everyday sneaker with responsive cushioning.","7,8,9,10,11","/images/nike.svg",25),
            P("Adidas Ultraboost","Adidas",180,"Premium running sneaker designed for daily comfort.","8,9,10,11,12","/images/adidas.svg",15),
            P("New Balance 550","New Balance",120,"Classic court-inspired lifestyle sneaker.","7,8,9,10,11","/images/newbalance.svg",30),
            P("Puma RS-X","Puma",110,"Bold retro runner with supportive cushioning.","8,9,10,11","/images/puma.svg",20),
            P("ASICS GEL-Kayano","ASICS",165,"Stable running shoe with GEL cushioning.","7,8,9,10,11,12","/images/asics.svg",16));
        await context.SaveChangesAsync();
    }
    private static Product P(string n,string b,decimal price,string d,string sizes,string image,int stock)=>new(){Id=Guid.NewGuid(),Name=n,Brand=b,Price=price,Description=d,SizesCsv=sizes,ImageUrl=image,StockQty=stock,CreatedAt=DateTime.UtcNow};
}
