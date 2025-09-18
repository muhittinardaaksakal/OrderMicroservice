using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Data.Configurations;

public class OrderTourProductPaxConfiguration : IEntityTypeConfiguration<OrderTourProductPax>
{
    public void Configure(EntityTypeBuilder<OrderTourProductPax> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.OrderTourProductId)
            .IsRequired();

        // Configure foreign key relationship
        builder.HasOne<Domain.Entities.Order>()
            .WithMany(o => o.TourProductPax)
            .HasForeignKey(o => o.OrderTourProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.OwnsOne(o => o.Name, name =>
        {
            name.Property(n => n.FirstName)
                .HasColumnName("FirstName")
                .HasMaxLength(100)
                .IsRequired();

            name.Property(n => n.LastName)
                .HasColumnName("LastName")
                .HasMaxLength(100)
                .IsRequired();
        });

        builder.Property(o => o.BirthDate)
            .IsRequired();

        builder.OwnsOne(o => o.Email, email =>
        {
            email.Property(e => e.Value)
                .HasColumnName("Email")
                .HasMaxLength(255)
                .IsRequired();
        });

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        builder.Property(o => o.UpdatedAt);

        // Configure table name
        builder.ToTable("OrderTourProductPax");
    }
}
