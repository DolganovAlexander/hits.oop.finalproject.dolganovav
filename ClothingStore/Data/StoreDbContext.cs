using ClothingStore.Models;
using Microsoft.EntityFrameworkCore;

namespace ClothingStore.Data;

public class StoreDbContext : DbContext
{
    public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Outerwear> Outerwears => Set<Outerwear>();
    public DbSet<CasualWear> CasualWears => Set<CasualWear>();
    public DbSet<Footwear> Footwears => Set<Footwear>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasDiscriminator<string>("ProductType")
            .HasValue<Outerwear>("Outerwear")
            .HasValue<CasualWear>("CasualWear")
            .HasValue<Footwear>("Footwear");

        modelBuilder.Entity<Order>()
            .HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
