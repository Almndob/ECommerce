
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            
            builder.ToTable("OrderItems");

       
            builder.HasKey(item => item.Id);

            
            builder.Property(item => item.ProductName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(item => item.Quantity)
                .IsRequired();

            builder.Property(item => item.UnitPrice)
                .HasPrecision(18,2)
                .IsRequired();

            builder.Property(item => item.SubTotal)
                 .HasPrecision(18, 2)
                .IsRequired();

          
            builder.HasOne(item => item.Order)
                .WithMany(order => order.Items)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

           
            builder.HasOne(item => item.product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            
            builder.HasIndex(item => item.OrderId);
        }
    }
}
