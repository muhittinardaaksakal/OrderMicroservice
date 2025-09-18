using Microsoft.EntityFrameworkCore;
using Order.Domain.Entities;
using Order.Domain.ValueObjects;
using Order.Infrastructure.Data.Configurations;

namespace Order.Infrastructure.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<Domain.Entities.Order> Orders { get; set; }
    public DbSet<OrderTourProductPrice> OrderTourProductPrices { get; set; }
    public DbSet<OrderTourProductPax> OrderTourProductPax { get; set; }
    public DbSet<Currency> Currencies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderTourProductPriceConfiguration());
        modelBuilder.ApplyConfiguration(new OrderTourProductPaxConfiguration());
        modelBuilder.ApplyConfiguration(new CurrencyConfiguration());

        // Seed data
        modelBuilder.Entity<Currency>().HasData(
            new Currency("US Dollar", "USD", 1.0m) { Id = Guid.Parse("11111111-1111-1111-1111-111111111111") },
            new Currency("Euro", "EUR", 0.85m) { Id = Guid.Parse("22222222-2222-2222-2222-222222222222") },
            new Currency("Turkish Lira", "TRY", 30.0m) { Id = Guid.Parse("33333333-3333-3333-3333-333333333333") }
        );
    }
}
