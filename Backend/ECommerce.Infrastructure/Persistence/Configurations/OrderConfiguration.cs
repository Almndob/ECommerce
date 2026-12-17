
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration: IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(order => order.Id);
            builder.Property(order => order.UserId)
                .IsRequired()
                .HasMaxLength(450);
            builder.Property(order => order.Status)
                   .HasConversion<string>()
                   .HasMaxLength(30)
                   .IsRequired();
            builder.Property(order => order.SubTotal)
                   .HasPrecision(18, 2)
                   .IsRequired();
            builder.Property(order => order.ShippingFee)
            .HasPrecision(18, 2)
            .IsRequired();
            builder.Property(order => order.TaxAmount)
            .HasPrecision(18, 2)
            .IsRequired();
            builder.Property(order => order.DiscountAmount)
            .HasPrecision(18, 2)
            .IsRequired();
            builder.Property(order => order.TotalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

            builder.Property(order => order.CreateAtUtc)
                   .IsRequired();

            builder.Property(order => order.UpdateAtUtc)
                   .IsRequired(false);

            builder.HasMany(order => order.Items)
                   .WithOne(item => item.Order)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(order => new
            {
                order.UserId,
                order.CreateAtUtc
            });
            builder.HasIndex(order => order.Status);



        }
    }
}
