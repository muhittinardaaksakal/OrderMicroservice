using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Data.Configurations;

public class OrderTourProductPriceConfiguration : IEntityTypeConfiguration<OrderTourProductPrice>
{
    public void Configure(EntityTypeBuilder<OrderTourProductPrice> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.TourProductId)
            .IsRequired();

        builder.OwnsOne(o => o.Amount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("Amount")
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("Currency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(o => o.CurrencyId)
            .IsRequired();

        builder.Property(o => o.DeletedAt);

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        builder.Property(o => o.UpdatedAt);

        // Configure table name
        builder.ToTable("OrderTourProductPrices");
    }
}
