using Microsoft.EntityFrameworkCore;
using MyStreet.Domain.Entities;
namespace MyStreet.Infrastructure.Data;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options){}
    public DbSet<User> Users=>Set<User>(); public DbSet<Product> Products=>Set<Product>(); public DbSet<Order> Orders=>Set<Order>(); public DbSet<OrderItem> OrderItems=>Set<OrderItem>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<User>().HasIndex(x=>x.Email).IsUnique();
        b.Entity<Order>().HasOne(x=>x.User).WithMany(x=>x.Orders).HasForeignKey(x=>x.UserId);
        b.Entity<OrderItem>().HasOne(x=>x.Order).WithMany(x=>x.Items).HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<OrderItem>().HasOne(x=>x.Product).WithMany(x=>x.OrderItems).HasForeignKey(x=>x.ProductId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Product>().Property(x=>x.Price).HasPrecision(10,2); b.Entity<Order>().Property(x=>x.TotalAmount).HasPrecision(10,2); b.Entity<OrderItem>().Property(x=>x.Price).HasPrecision(10,2);
    }
}
