using FoodOrderingSystem.Models;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<FoodItem> FoodItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<DeliveryAgent> DeliveryAgents { get; set; }

    public DbSet<User> Users { get; set; }
    // Other DbSet properties and DbContext configuration...
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FoodItem>()
            .Property(bi => bi.Price)
            .HasPrecision(18, 2); // Example precision and scale

        modelBuilder.Entity<Order>()
            .Property(o => o.Discount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.FinalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasPrecision(18, 2);
    }
}