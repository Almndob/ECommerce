
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Configure table name
            builder.ToTable("Products", table =>
            {
                table.HasCheckConstraint(
                    "CK_Products_Price",
                    "[Price] >= 0");

                table.HasCheckConstraint(
                    "CK_Products_StockQuantity",
                    "[StockQuantity] >= 0");
            });

            // Configure Primary Key
            builder.HasKey(p => p.Id);

            // Configure Name
            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(225);

            // Configure Description
            builder.Property(p => p.Description)
                   .IsRequired(false)
                   .HasMaxLength(1000);

            // Configure Price
            builder.Property(p => p.Price)
                   .IsRequired()
                   .HasPrecision(18, 2);

            // Configure Stock Quantity
            builder.Property(p => p.StockQuantity)
                   .IsRequired();

            // Configure IsActive
            builder.Property(p => p.IsActive)
                   .IsRequired()
                   .HasDefaultValue(true);

            // Configure CreatedAtUtc
            builder.Property(p => p.CreatedAtUtc)
                   .IsRequired();

            // Configure UpdatedAtUtc
            builder.Property(p => p.UpdatedAtUtc)
                   .IsRequired(false);

            // Configure Category Relationship (One-to-Many)
            builder.HasOne(p => p.Category)
                   .WithMany(c => c.Products)
                   .HasForeignKey(p => p.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Configure Indexes
            builder.HasIndex(p => p.CategoryId);

            builder.HasIndex(p => p.IsActive);
        }
    }
}
